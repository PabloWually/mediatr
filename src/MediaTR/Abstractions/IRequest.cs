namespace MediaTR.Abstractions;

/// <summary>
/// Marker interface for requests that return a response.
/// </summary>
/// <typeparam name="TResponse">The type of response returned by the request.</typeparam>
public interface IRequest<out TResponse>
{
}

/// <summary>
/// Marker interface for requests that do not return a response (void).
/// </summary>
public interface IRequest : IRequest<Unit>
{
}
