using System.ComponentModel.DataAnnotations;
using GestionSolicitudes.Api.Constants;

namespace GestionSolicitudes.Api.DTOs
{
    /// <summary>
    /// Datos necesarios para registrar una nueva solicitud.
    /// </summary>
    public class CrearSolicitudDto
    {
        /// <summary>
        /// Título de la solicitud. Es obligatorio y admite máximo 100 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la solicitud. Es obligatoria y admite máximo 500 caracteres.
        /// </summary>
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Estado inicial de la solicitud. Valores permitidos: Pendiente, En proceso o Finalizada.
        /// </summary>
        [Required(ErrorMessage = "El estado es obligatorio.")]
        [RegularExpression(
            SolicitudEstados.PatronRegex,
            ErrorMessage = "El estado debe ser Pendiente, En proceso o Finalizada."
        )]
        public string Estado { get; set; } = string.Empty;
    }
}