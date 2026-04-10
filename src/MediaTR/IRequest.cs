namespace MediaTR;

// CA1040: "Avoid empty interfaces" — Se suprime intencionalmente.
// Las interfaces marcador (IBaseRequest, IRequest<T>) son un patrón de diseño legítimo
// en bibliotecas de mensajería; permiten constrain genérico y polimorfismo sin métodos.
#pragma warning disable CA1040

/// <summary>
/// Marcador base para todas las solicitudes.
/// No implementar directamente; usar <see cref="IRequest{TResponse}"/>.
/// </summary>
public interface IBaseRequest { }

/// <summary>
/// Representa una solicitud que produce una respuesta de tipo <typeparamref name="TResponse"/>.
/// Implementar esta interfaz en cualquier mensaje que desees enviar a través del Mediator.
/// </summary>
/// <typeparam name="TResponse">
/// El tipo del valor de retorno. Usar <see cref="Unit"/> cuando no haya respuesta útil.
/// </typeparam>
/// <example>
/// <code>
/// public sealed record ObtenerClienteQuery(int Id) : IRequest&lt;ClienteDto&gt;;
/// public sealed record CrearClienteCommand(string Nombre)  : IRequest&lt;Unit&gt;;
/// </code>
/// </example>
public interface IRequest<out TResponse> : IBaseRequest { }

#pragma warning restore CA1040
