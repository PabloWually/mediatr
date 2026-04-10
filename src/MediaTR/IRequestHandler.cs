namespace MediaTR;

/// <summary>
/// Define el contrato para el manejador de la solicitud <typeparamref name="TRequest"/>.
/// Cada handler encapsula la lógica de negocio para un tipo de request específico.
/// </summary>
/// <typeparam name="TRequest">El tipo de la solicitud a manejar.</typeparam>
/// <typeparam name="TResponse">El tipo de la respuesta producida.</typeparam>
/// <example>
/// <code>
/// public sealed class ObtenerClienteHandler
///     : IRequestHandler&lt;ObtenerClienteQuery, ClienteDto&gt;
/// {
///     public ValueTask&lt;ClienteDto&gt; Handle(
///         ObtenerClienteQuery request,
///         CancellationToken cancellationToken)
///     {
///         // lógica de negocio aquí
///         return ValueTask.FromResult(new ClienteDto(request.Id, "Ana"));
///     }
/// }
/// </code>
/// </example>
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Maneja la solicitud y retorna la respuesta de forma asíncrona.
    /// </summary>
    /// <param name="request">La solicitud a procesar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Un <see cref="ValueTask{TResponse}"/> con el resultado del handler.</returns>
    ValueTask<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
