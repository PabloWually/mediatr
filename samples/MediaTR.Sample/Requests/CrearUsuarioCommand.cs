using MediaTR;

namespace MediaTR.Sample.Requests;

// ══════════════════════════════════════════════════════════════════════════════
//  CrearUsuarioCommand — Command
//
//  Representa una operación de escritura (command).
//  Usa Unit como tipo de respuesta porque no necesita devolver datos útiles,
//  solo confirmar que la operación fue exitosa (sin lanzar excepción).
// ══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Solicita la creación de un nuevo usuario en el sistema.
/// </summary>
internal sealed record CrearUsuarioCommand(
    string Nombre,
    string Email,
    string Rol = "Usuario") : IRequest<Unit>;
