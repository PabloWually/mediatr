using MediaTR;
using MediaTR.Sample.Requests;

namespace MediaTR.Sample.Handlers;

/// <summary>
/// Maneja <see cref="CrearUsuarioCommand"/>.
/// Retorna <see cref="Unit"/> porque no hay datos útiles que devolver.
/// </summary>
internal sealed class CrearUsuarioHandler
    : IRequestHandler<CrearUsuarioCommand, Unit>
{
    // En una aplicación real aquí se inyectarían repositorios, loggers, etc.
    // public CrearUsuarioHandler(IUsuarioRepositorio repo, ILogger<CrearUsuarioHandler> logger) { ... }

    /// <inheritdoc />
    public ValueTask<Unit> Handle(
        CrearUsuarioCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Validación de negocio
        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(request));

        if (!request.Email.Contains('@', StringComparison.Ordinal))
            throw new ArgumentException("El email no tiene formato válido.", nameof(request));

        // Lógica de negocio simulada
        Console.WriteLine($"    ↳ [CrearUsuarioHandler] Creando usuario:");
        Console.WriteLine($"         Nombre : {request.Nombre}");
        Console.WriteLine($"         Email  : {request.Email}");
        Console.WriteLine($"         Rol    : {request.Rol}");

        // Unit.Task: ValueTask<Unit> preconstruida, sin allocaciones
        return Unit.Task;
    }
}
