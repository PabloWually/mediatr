using MediaTR;

namespace MediaTR.Sample.Requests;

// ══════════════════════════════════════════════════════════════════════════════
//  ObtenerDatosRequest — Query
//
//  Representa una solicitud de lectura (query).
//  Al implementar IRequest<ObtenerDatosResponse> le indicamos al Mediator:
//    "quien maneje este mensaje DEBE devolver un ObtenerDatosResponse"
//
//  El source generator detectará esta relación y la usará para generar
//  la entrada en la tabla de despacho.
// ══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Solicita los datos de un elemento por su identificador.
/// </summary>
/// <param name="Id">Identificador único del elemento a consultar.</param>
internal sealed record ObtenerDatosRequest(int Id) : IRequest<ObtenerDatosResponse>;

/// <summary>
/// Datos del elemento consultado.
/// </summary>
internal sealed record ObtenerDatosResponse(
    int    Id,
    string Nombre,
    string Email,
    string Descripcion);
