namespace GestionSolicitudes.Api.DTOs
{
    /// <summary>
    /// Representa la información de una solicitud devuelta por la API.
    /// </summary>
    public class SolicitudRespuestaDto
    {
        /// <summary>
        /// Identificador único de la solicitud.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título de la solicitud.
        /// </summary>
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la solicitud.
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Estado actual de la solicitud.
        /// </summary>
        public string Estado { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora UTC en que se creó la solicitud.
        /// </summary>
        public DateTime FechaCreacion { get; set; }
    }
}