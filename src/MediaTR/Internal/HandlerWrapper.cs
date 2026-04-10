using Microsoft.Extensions.DependencyInjection;

namespace MediaTR.Internal;

// ══════════════════════════════════════════════════════════════════════════════
//  IHandlerWrapper<TResponse>
//
//  Contrato interno que actúa como "bisagra" entre el diccionario de despacho
//  (que trabaja con object para poder almacenar wrappers de diferentes TResponse)
//  y el método genérico Send<TResponse> del Mediator.
//
//  El truco: aunque el diccionario guarda 'object', el cast a IHandlerWrapper<TResponse>
//  en el método Send es seguro porque el source generator GARANTIZA que la entrada
//  [typeof(ObtenerDatosRequest)] siempre contiene un HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>,
//  y HandlerWrapper<,> implementa IHandlerWrapper<ObtenerDatosResponse>.
//  TResponse en ese punto ya está resuelto (es ObtenerDatosResponse) → el cast es válido.
// ══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Contrato interno de despacho. Permite que la tabla de dispatch sea tipada en TResponse
/// sin perder la capacidad de almacenar wrappers de múltiples requests en el mismo diccionario.
/// </summary>
/// <remarks>
/// <b>No usar directamente.</b> Esta interfaz es consumida exclusivamente por el código
/// generado por <c>MediaTR.SourceGenerator</c>.
/// </remarks>
public interface IHandlerWrapper<TResponse>
{
    /// <summary>
    /// Resuelve el handler desde el contenedor de DI y lo invoca con el request concreto.
    /// No hay reflexión: el tipo del handler se conoce en compile-time gracias al source generator.
    /// </summary>
    ValueTask<TResponse> Handle(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken);
}

// ══════════════════════════════════════════════════════════════════════════════
//  HandlerWrapper<TRequest, TResponse>
//
//  Implementación concreta del puente.
//  El source generator instancia este tipo con los tipos concretos del handler descubierto,
//  por ejemplo: new HandlerWrapper<ObtenerDatosRequest, ObtenerDatosResponse>()
//
//  Flujo de despacho completo (100% sin reflexión en hot-path):
//
//    1. mediator.Send(new ObtenerDatosRequest(1))
//       └─ TResponse inferido como ObtenerDatosResponse en compile-time
//
//    2. _dispatchTable[typeof(ObtenerDatosRequest)]
//       └─ O(1), FrozenDictionary
//
//    3. cast a IHandlerWrapper<ObtenerDatosResponse>
//       └─ cast directo, sin reflexión
//
//    4. wrapper.Handle(sp, request, ct)
//       └─ sp.GetRequiredService<IRequestHandler<ObtenerDatosRequest, ObtenerDatosResponse>>()
//          └─ DI resuelve el handler registrado (ObtenerDatosHandler)
//
//    5. handler.Handle((ObtenerDatosRequest)request, ct)
//       └─ llamada directa al método de la interfaz, sin MethodInfo.Invoke ni Activator
// ══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Adaptador genérico que conecta el despacho polimórfico (IRequest&lt;TResponse&gt;)
/// con el handler concreto (IRequestHandler&lt;TRequest, TResponse&gt;).
/// </summary>
/// <typeparam name="TRequest">Tipo concreto de la solicitud.</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta producida.</typeparam>
public sealed class HandlerWrapper<TRequest, TResponse> : IHandlerWrapper<TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public ValueTask<TResponse> Handle(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
    {
        // GetRequiredService<T>() es la API genérica de DI: ninguna reflexión aquí.
        // El compilador y el runtime de AOT conocen T = IRequestHandler<TRequest,TResponse>
        // de forma estática porque TRequest y TResponse son parámetros genéricos del wrapper.
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        // El cast es seguro: el source generator garantiza que 'request' es siempre TRequest
        // cuando este wrapper está en la tabla para typeof(TRequest).
        return handler.Handle((TRequest)request, cancellationToken);
    }
}
