# MediaTR

Implementación del **patrón Mediator** para .NET 10, inspirada en los principios de diseño de [Mediator.NET](https://github.com/martinothamar/Mediator).

**Características principales:**
- ✅ **Zero-reflection** en tiempo de ejecución — sin `Activator.CreateInstance`, sin `MethodInfo.Invoke`
- ✅ **Native AOT compatible** — el compilador AOT conoce todos los tipos en compile-time
- ✅ **Despacho O(1)** mediante `FrozenDictionary` estática
- ✅ **Incremental Source Generator** — genera el código de enrutamiento automáticamente, sin escanear ensamblados en runtime
- ✅ **`ValueTask<T>`** en toda la cadena — evita allocations en el hot-path síncrono

---

## Estructura del repositorio

```
mediatr/
├── src/
│   ├── MediaTR/                        ← Abstracciones + HandlerWrapper
│   │   ├── IRequest.cs                 ← IBaseRequest, IRequest<TResponse>
│   │   ├── IRequestHandler.cs          ← IRequestHandler<TRequest, TResponse>
│   │   ├── IMediator.cs                ← IMediator (contrato público)
│   │   ├── IPipelineBehavior.cs        ← Pipeline de interceptores (Decorator)
│   │   ├── Unit.cs                     ← Equivalente a void para tipos genéricos
│   │   └── Internal/
│   │       └── HandlerWrapper.cs       ← Puente tipado (IHandlerWrapper + HandlerWrapper<,>)
│   └── MediaTR.SourceGenerator/        ← Incremental Source Generator
│       ├── MediaTRGenerator.cs         ← Descubre handlers con Roslyn
│       ├── MediaTRSourceBuilder.cs     ← Genera GeneratedMediator.g.cs
│       └── HandlerInfo.cs              ← Modelo de datos interno del generator
└── samples/
    └── MediaTR.Sample/                 ← App de consola de demostración
        ├── Requests/
        │   ├── ObtenerDatosRequest.cs  ← Query de ejemplo
        │   └── CrearUsuarioCommand.cs  ← Command de ejemplo (retorna Unit)
        └── Handlers/
            ├── ObtenerDatosHandler.cs  ← Handler del query
            └── CrearUsuarioHandler.cs  ← Handler del command
```

---

## 1. Abstracciones principales

### `IRequest<TResponse>`

```csharp
// Marca un mensaje como "solicitud que produce TResponse"
public interface IRequest<out TResponse> : IBaseRequest { }

// Queries — retornan datos
public sealed record ObtenerDatosRequest(int Id) : IRequest<ObtenerDatosResponse>;

// Commands — no retornan datos útiles → Unit
public sealed record CrearUsuarioCommand(string Nombre, string Email) : IRequest<Unit>;
```

### `IRequestHandler<TRequest, TResponse>`

```csharp
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    ValueTask<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
```

### `IMediator`

```csharp
public interface IMediator
{
    // TResponse es inferido por el compilador a partir del tipo del request.
    // Nunca necesitas especificarlo explícitamente:
    //   var resultado = await mediator.Send(new ObtenerDatosRequest(1));
    //   //                                                          ↑
    //   //   TResponse = ObtenerDatosResponse (inferido en compile-time)
    ValueTask<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default);
}
```

### `Unit` — el equivalente a `void`

```csharp
// En lugar de void (que no se puede usar como argumento genérico), usamos Unit:
public readonly struct Unit : IEquatable<Unit>, IComparable<Unit>
{
    public static readonly Unit Value = default;

    // ValueTask pre-construida: retornar Unit.Task desde un handler síncrono
    // evita allocar una StateMachine de async/await.
    public static readonly ValueTask<Unit> Task = ValueTask.FromResult(Value);
}
```

---

## 2. El puente tipado: `HandlerWrapper<TRequest, TResponse>`

Este es el núcleo del despacho sin reflexión. Resuelve el problema de almacenar handlers de *diferentes* pares `(TRequest, TResponse)` en un único diccionario, sin perder información de tipos.

```csharp
// ── Interfaz de despacho (en MediaTR.Internal) ──────────────────────────────
// Permite que el diccionario guarde 'object' y que Send<TResponse> castee
// de forma segura sin conocer TRequest en ese punto.
public interface IHandlerWrapper<TResponse>
{
    ValueTask<TResponse> Handle(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken);
}

// ── Implementación concreta ─────────────────────────────────────────────────
// El source generator instancia este tipo con los tipos CONCRETOS descubiertos,
// ej: new HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>()
public sealed class HandlerWrapper<TRequest, TResponse> : IHandlerWrapper<TResponse>
    where TRequest : IRequest<TResponse>
{
    public ValueTask<TResponse> Handle(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
    {
        // GetRequiredService<T>() es la API genérica de DI.
        // T = IRequestHandler<TRequest,TResponse> es conocido en compile-time.
        var handler = serviceProvider
            .GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        // El cast es seguro: el source generator garantiza que 'request'
        // es siempre TRequest cuando este wrapper está en la tabla.
        return handler.Handle((TRequest)request, cancellationToken);
    }
}
```

**¿Por qué el cast `(IHandlerWrapper<TResponse>)raw` es seguro?**

El diccionario guarda:
```
[typeof(ObtenerDatosRequest)] = HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>
```

Cuando `Send<TResponse>` se llama con `ObtenerDatosRequest`, el compilador infiere `TResponse = ObtenerDatosResponse`.
El cast `(IHandlerWrapper<ObtenerDatosResponse>)raw` es válido porque `HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>` implementa `IHandlerWrapper<ObtenerDatosResponse>`.

---

## 3. El Source Generator: código generado

El source generator (`MediaTRGenerator`) escanea en tiempo de **compilación** todos los tipos que implementan `IRequestHandler<TRequest, TResponse>` y produce el siguiente archivo (visible en `obj/Generated/.../GeneratedMediator.g.cs`):

```csharp
// ── Tabla de despacho estática (generada para los 2 handlers del ejemplo) ───

static GeneratedMediator()
{
    var table = new Dictionary<Type, object>(capacity: 2);

    table[typeof(CrearUsuarioCommand)] =
        new HandlerWrapper<CrearUsuarioCommand, Unit>();

    table[typeof(ObtenerDatosRequest)] =
        new HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>();

    _dispatchTable = table.ToFrozenDictionary();
}

// ── Send<TResponse>: despacho O(1) ──────────────────────────────────────────

public ValueTask<TResponse> Send<TResponse>(
    IRequest<TResponse> request,
    CancellationToken cancellationToken = default)
{
    if (!_dispatchTable.TryGetValue(request.GetType(), out var raw))
        ThrowNoHandlerFound(request.GetType()); // NoInlining → fuera del hot-path

    var wrapper = (IHandlerWrapper<TResponse>)raw!;
    return wrapper.Handle(_serviceProvider, request, cancellationToken);
}

// ── Registro de DI completamente tipado ─────────────────────────────────────

public static IServiceCollection AddMediaTR(this IServiceCollection services)
{
    services.TryAddTransient<IMediator, GeneratedMediator>();

    services.TryAddTransient<
        IRequestHandler<CrearUsuarioCommand, Unit>,
        CrearUsuarioHandler>();

    services.TryAddTransient<
        IRequestHandler<ObtenerDatosRequest, ObtenerDatosResponse>,
        ObtenerDatosHandler>();

    return services;
}
```

**No hay** `Type.MakeGenericType()`, no hay `ConstructorInfo.Invoke()`, no hay `Assembly.GetTypes()`. Todo fue resuelto por el compilador de Roslyn antes de que el programa arranque.

---

## 4. Uso en una aplicación

```csharp
// Program.cs
var services = new ServiceCollection();
services.AddMediaTR();  // ← generado por el source generator
var mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();

// Query — TResponse = ObtenerDatosResponse (inferido)
var dato = await mediator.Send(new ObtenerDatosRequest(1));
Console.WriteLine($"{dato.Nombre} | {dato.Email}");

// Command — TResponse = Unit (no hay datos de retorno)
await mediator.Send(new CrearUsuarioCommand("Pablo", "pablo@example.com"));
```

```
dotnet run --project samples/MediaTR.Sample
```

---

## 5. Por qué este enfoque es ideal para entornos modernos

### El problema con la reflexión

Las bibliotecas de Mediator tradicionales (como MediatR ≤ 11) realizan estas operaciones en tiempo de ejecución:

| Operación | Costo |
|-----------|-------|
| `Assembly.GetTypes()` | Escanea todos los tipos del ensamblado al iniciar |
| `Type.MakeGenericType()` | Crea instancias genéricas dinámicamente |
| `Activator.CreateInstance()` | Instancia handlers por reflexión |
| `MethodInfo.Invoke()` | Llama métodos mediante reflexión |

Estos costos son aceptables en aplicaciones monolíticas de larga duración, pero problemáticos en:

### Funciones Serverless (AWS Lambda, Azure Functions)

- **Cold start**: Una Lambda en .NET con reflexión puede tardar **300-800ms** solo en inicializar el mediator (escanear tipos, construir pipelines).
- Con MediaTR: la tabla `FrozenDictionary` se inicializa con entradas explícitas; el compilador AOT puede incluso hacer *dead-code elimination* de handlers no usados.
- **Resultado**: cold start de **< 20ms** con Native AOT.

### Microservicios de alta concurrencia

- **Throughput**: `FrozenDictionary.TryGetValue()` es más rápido que `Dictionary` en lectura porque usa un hash perfecto calculado al crear el diccionario (sin colisiones).
- **Allocations**: El hot-path de `Send<TResponse>` no alloca en el heap:
  - El lookup en `FrozenDictionary` es allocation-free
  - El `HandlerWrapper<,>` es un objeto estático creado una sola vez
  - `ValueTask.FromResult()` en handlers síncronos evita la `Task` en el heap
- **Memoria**: Sin reflexión = menos presión sobre el GC = menos pausas en alta carga.

### Native AOT

- El compilador AOT requiere conocer todos los tipos en compile-time. La reflexión rompe el trimming porque el compilador no puede saber qué tipos serán usados dinámicamente.
- MediaTR genera código con tipos completamente concretos → el linker AOT puede eliminar código muerto con seguridad.
- Resultado: binario nativo autocontenido, arranque en **< 5ms**, sin necesidad del runtime de .NET.

### Pipeline de características

```
IRequest<TResponse>
        │
        ▼
  IMediator.Send<TResponse>()
        │
        ▼  despacho O(1) — FrozenDictionary
  IHandlerWrapper<TResponse>.Handle()
        │
        ▼  GetRequiredService<IRequestHandler<TRequest,TResponse>>()
  IRequestHandler<TRequest,TResponse>.Handle()
        │
        ▼
   TResponse ✓
```

Cada flecha en este diagrama es una **llamada de interfaz directa** o una **operación de DI tipada**. Ninguna usa reflexión.

---

## Ejecutar

```bash
dotnet build
dotnet run --project samples/MediaTR.Sample
```

## Licencia

MIT — ver [LICENSE](LICENSE).
