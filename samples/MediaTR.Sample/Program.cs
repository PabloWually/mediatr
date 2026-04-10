// ┌──────────────────────────────────────────────────────────────────────────┐
// │  MediaTR — Demo de aplicación de consola                                 │
// │  Patrón Mediator de alto rendimiento, sin reflexión, Native AOT ready    │
// └──────────────────────────────────────────────────────────────────────────┘

using MediaTR;
using MediaTR.Sample.Requests;
using Microsoft.Extensions.DependencyInjection;

// ── Banner ─────────────────────────────────────────────────────────────────
Console.WriteLine();
Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║          MediaTR — Patrón Mediator para .NET 8           ║");
Console.WriteLine("║    Zero-Reflection · FrozenDictionary · Native AOT       ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
Console.WriteLine();

// ── Configuración del contenedor de DI ─────────────────────────────────────
//
//  AddMediaTR() es el método generado por el source generator.
//  Registra:
//    • GeneratedMediator  como  IMediator                                       (Transient)
//    • ObtenerDatosHandler como IRequestHandler<ObtenerDatosRequest, ...>       (Transient)
//    • CrearUsuarioHandler  como IRequestHandler<CrearUsuarioCommand, Unit>      (Transient)
//
//  Si abres obj/Generated/.../GeneratedMediator.g.cs puedes ver el código
//  que el source generator produjo para esta solución en particular.
//
var services = new ServiceCollection();
services.AddMediaTR();   // ← código 100% generado, sin reflexión
var provider = services.BuildServiceProvider();

// ── Obtener el Mediator desde el contenedor ─────────────────────────────────
//  El tipo concreto es GeneratedMediator, pero el código solo conoce IMediator.
//  Esto es Inversion of Control: nadie depende de la implementación concreta.
var mediator = provider.GetRequiredService<IMediator>();

Console.WriteLine("✓ Contenedor de DI configurado.");
Console.WriteLine("✓ GeneratedMediator inyectado como IMediator.");
Console.WriteLine("✓ 2 handlers registrados (ObtenerDatosHandler, CrearUsuarioHandler).");
Console.WriteLine();

// ══════════════════════════════════════════════════════════════════════════════
//  CASO 1 — Query: ObtenerDatosRequest
//
//  Flujo interno (sin reflexión):
//    1. mediator.Send(new ObtenerDatosRequest(2))
//       TResponse = ObtenerDatosResponse  (inferido por el compilador en compile-time)
//    2. _dispatchTable[typeof(ObtenerDatosRequest)]   → O(1) FrozenDictionary
//       → HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>
//    3. wrapper.Handle(serviceProvider, request, ct)
//       → sp.GetRequiredService<IRequestHandler<ObtenerDatosRequest,ObtenerDatosResponse>>()
//       → handler.Handle(request, ct)   ← llamada directa de interfaz, sin MethodInfo.Invoke
// ══════════════════════════════════════════════════════════════════════════════
Console.WriteLine("──────────────────────────────────────────────────────────");
Console.WriteLine("📋  CASO 1: Query — ObtenerDatosRequest");
Console.WriteLine("──────────────────────────────────────────────────────────");

foreach (var id in new[] { 1, 2, 3 })
{
    Console.WriteLine($"  → mediator.Send(new ObtenerDatosRequest({id}))");
    var resultado = await mediator.Send(new ObtenerDatosRequest(id)).ConfigureAwait(false);
    Console.WriteLine($"  ← Respuesta: [{resultado.Id}] {resultado.Nombre} | {resultado.Email}");
    Console.WriteLine($"               {resultado.Descripcion}");
    Console.WriteLine();
}

// ══════════════════════════════════════════════════════════════════════════════
//  CASO 2 — Command: CrearUsuarioCommand
//
//  Retorna Unit porque el emisor no necesita datos del resultado;
//  solo quiere saber si la operación tuvo éxito (sin excepción = éxito).
// ══════════════════════════════════════════════════════════════════════════════
Console.WriteLine("──────────────────────────────────────────────────────────");
Console.WriteLine("✏️   CASO 2: Command — CrearUsuarioCommand");
Console.WriteLine("──────────────────────────────────────────────────────────");

Console.WriteLine("  → mediator.Send(new CrearUsuarioCommand(...))");
await mediator.Send(new CrearUsuarioCommand(
    Nombre: "Pablo Pérez",
    Email:  "pablo@example.com",
    Rol:    "Administrador")).ConfigureAwait(false);

Console.WriteLine("  ← Resultado: Unit ()  — operación completada sin errores.");
Console.WriteLine();

// ══════════════════════════════════════════════════════════════════════════════
//  CASO 3 — Request sin handler registrado
//  Demuestra que el error es claro y ocurre en el dispatch, no en el handler.
// ══════════════════════════════════════════════════════════════════════════════
Console.WriteLine("──────────────────────────────────────────────────────────");
Console.WriteLine("⚠️   CASO 3: Request sin handler registrado");
Console.WriteLine("──────────────────────────────────────────────────────────");

try
{
    // RequestHuerfanoRequest no tiene handler → el GeneratedMediator lanza
    // InvalidOperationException inmediatamente en el lookup de la tabla.
    await mediator.Send(new RequestHuerfanoRequest()).ConfigureAwait(false);
}
catch (InvalidOperationException ex)
{
    var mensaje = ex.Message.Length > 80 ? ex.Message[..80] + "..." : ex.Message;
    Console.WriteLine($"  ← InvalidOperationException (esperada):");
    Console.WriteLine($"    {mensaje}");
}

// ── Resumen final ───────────────────────────────────────────────────────────
Console.WriteLine();
Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║  ✅ Ejecución completada                                 ║");
Console.WriteLine("║  • 0 usos de Activator.CreateInstance                    ║");
Console.WriteLine("║  • 0 usos de MethodInfo.Invoke                           ║");
Console.WriteLine("║  • 0 usos de Type.MakeGenericType                        ║");
Console.WriteLine("║  • Despacho O(1) via FrozenDictionary estática            ║");
Console.WriteLine("║  • Código de despacho generado 100% en compile-time      ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
Console.WriteLine();

await provider.DisposeAsync().ConfigureAwait(false);
