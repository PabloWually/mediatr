namespace MediaTR;

/// <summary>
/// Punto de entrada central del patrón Mediator.
/// Desacopla al emisor de una solicitud de su handler concreto.
/// La implementación real (<c>GeneratedMediator</c>) es producida por el source generator
/// y despacha mensajes sin ninguna reflexión en tiempo de ejecución.
/// </summary>
public interface IMediator
{
    /// <summary>
    /// Envía la solicitud al handler correspondiente y retorna su respuesta.
    /// El despacho se resuelve en O(1) mediante una tabla estática compilada
    /// por el source generator; no hay reflexión, ni boxing innecesario.
    /// </summary>
    /// <typeparam name="TResponse">El tipo de retorno inferido del request.</typeparam>
    /// <param name="request">La solicitud a enviar. No puede ser <see langword="null"/>.</param>
    /// <param name="cancellationToken">Token de cancelación opcional.</param>
    /// <returns>
    /// Un <see cref="ValueTask{TResponse}"/> que representa la operación asíncrona.
    /// </returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="request"/> es null.</exception>
    /// <exception cref="InvalidOperationException">
    /// Si no existe ningún handler registrado para el tipo de request enviado.
    /// </exception>
    ValueTask<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default);
}
