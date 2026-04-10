using MediaTR;
using MediaTR.Sample.Requests;

namespace MediaTR.Sample.Handlers;

// ══════════════════════════════════════════════════════════════════════════════
//  ObtenerDatosHandler
//
//  Handler concreto para ObtenerDatosRequest.
//  La única responsabilidad de este handler es satisfacer la solicitud;
//  no sabe nada del Mediator, del DI ni de quién lo llama.
//  Eso es el corazón del patrón: desacoplamiento total.
// ══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Maneja <see cref="ObtenerDatosRequest"/> y retorna un <see cref="ObtenerDatosResponse"/>.
/// </summary>
internal sealed class ObtenerDatosHandler
    : IRequestHandler<ObtenerDatosRequest, ObtenerDatosResponse>
{
    // Base de datos simulada en memoria
    private static readonly Dictionary<int, ObtenerDatosResponse> Almacen = new()
    {
        [1] = new(1, "Ana García",     "ana@example.com",    "Arquitecta de software senior"),
        [2] = new(2, "Carlos López",   "carlos@example.com", "Desarrollador backend .NET"),
        [3] = new(3, "María Rodríguez","maria@example.com",  "DevOps Engineer"),
    };

    /// <inheritdoc />
    public ValueTask<ObtenerDatosResponse> Handle(
        ObtenerDatosRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        Console.WriteLine($"    ↳ [ObtenerDatosHandler] Buscando Id={request.Id} en almacén...");

        if (!Almacen.TryGetValue(request.Id, out var dato))
            throw new KeyNotFoundException(
                $"No se encontró ningún registro con Id={request.Id}");

        // ValueTask.FromResult evita la allocación de una Task/StateMachine
        // cuando el resultado es síncrono (el caso más frecuente en cachés locales).
        return ValueTask.FromResult(dato);
    }
}
