using GestionSolicitudes.Api.Constants;
using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.DTOs
{
    /// <summary>
    /// Datos necesarios para actualizar una solicitud existente.
    /// </summary>
    public class ActualizarSolicitudDto
    {
        /// <summary>
        /// Nuevo título de la solicitud. Es obligatorio y admite máximo 100 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Nueva descripción de la solicitud. Es obligatoria y admite máximo 500 caracteres.
        /// </summary>
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Nuevo estado de la solicitud. Valores permitidos: Pendiente, En proceso o Finalizada.
        /// </summary>
        [Required(ErrorMessage = "El estado es obligatorio.")]
        [RegularExpression(
            SolicitudEstados.PatronRegex,
            ErrorMessage = "El estado debe ser Pendiente, En proceso o Finalizada."
        )]
        public string Estado { get; set; } = string.Empty;
    }
}