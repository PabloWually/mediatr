namespace MediaTR;

// CA1711: "Rename type ending in 'Delegate'" — Se suprime.
// RequestHandlerDelegate<TResponse> es el nombre establecido en la industria
// para este patrón (MediatR, Mediator.NET, etc.). Renombrarlo introduciría
// confusión innecesaria para desarrolladores familiarizados con el ecosistema.
#pragma warning disable CA1711

/// <summary>
/// Delegate que representa la siguiente etapa en el pipeline de ejecución.
/// </summary>
/// <typeparam name="TResponse">El tipo de la respuesta.</typeparam>
public delegate ValueTask<TResponse> RequestHandlerDelegate<TResponse>(
    CancellationToken cancellationToken);

#pragma warning restore CA1711

/// <summary>
/// Permite interceptar la ejecución de una solicitud antes y/o después
/// de que llegue a su handler concreto.
/// Implementa el patrón <em>Decorator</em> sobre la cadena de manejo.
/// </summary>
/// <typeparam name="TRequest">El tipo de la solicitud interceptada.</typeparam>
/// <typeparam name="TResponse">El tipo de la respuesta.</typeparam>
/// <example>
/// <code>
/// // Comportamiento de logging: registra duración de cada request
/// public sealed class LoggingBehavior&lt;TRequest, TResponse&gt;
///     : IPipelineBehavior&lt;TRequest, TResponse&gt;
///     where TRequest : IRequest&lt;TResponse&gt;
/// {
///     public async ValueTask&lt;TResponse&gt; Handle(
///         TRequest request,
///         RequestHandlerDelegate&lt;TResponse&gt; continuation,
///         CancellationToken cancellationToken)
///     {
///         var sw = Stopwatch.StartNew();
///         var result = await continuation(cancellationToken);
///         Console.WriteLine($"{typeof(TRequest).Name} tardó {sw.ElapsedMilliseconds}ms");
///         return result;
///     }
/// }
/// </code>
/// </example>
public interface IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Intercepta la solicitud. Llama a <paramref name="continuation"/> para continuar la cadena.
    /// </summary>
    // CA1716: parámetro "next" vs keyword de VB.NET.
    // Se suprime porque "next" es la terminología correcta en el patrón de pipeline/middleware
    // y esta librería no apunta a VB.NET.
#pragma warning disable CA1716
    ValueTask<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
#pragma warning restore CA1716
}
