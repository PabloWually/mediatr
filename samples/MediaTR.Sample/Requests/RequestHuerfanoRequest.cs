using MediaTR;

namespace MediaTR.Sample.Requests;

/// <summary>
/// Request de demostración sin handler registrado.
/// Usado únicamente para el Caso 3 del demo: muestra que el mediator
/// lanza un error claro y descriptivo cuando no existe handler para el tipo enviado.
/// </summary>
internal sealed record RequestHuerfanoRequest : IRequest<string>;
