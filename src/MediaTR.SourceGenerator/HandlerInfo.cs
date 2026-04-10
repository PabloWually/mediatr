// Nota: en netstandard2.0 no existen los records de C# 9+.
// Usamos una clase regular con propiedades de solo lectura.

namespace MediaTR.SourceGenerator
{
    /// <summary>
    /// Almacena la información de un handler descubierto por el source generator.
    /// Estos datos se usan para generar la tabla de despacho y las registraciones de DI.
    /// </summary>
    internal sealed class HandlerInfo
    {
        public HandlerInfo(
            string handlerFullName,
            string requestFullName,
            string responseFullName)
        {
            HandlerFullName = handlerFullName;
            RequestFullName = requestFullName;
            ResponseFullName = responseFullName;
        }

        /// <summary>Nombre completamente calificado del handler, e.g. "MediaTR.Sample.Handlers.ObtenerDatosHandler"</summary>
        public string HandlerFullName { get; }

        /// <summary>Nombre completamente calificado del request, e.g. "MediaTR.Sample.Requests.ObtenerDatosRequest"</summary>
        public string RequestFullName { get; }

        /// <summary>Nombre completamente calificado de la respuesta, e.g. "MediaTR.Sample.Requests.ObtenerDatosResponse"</summary>
        public string ResponseFullName { get; }
    }
}
