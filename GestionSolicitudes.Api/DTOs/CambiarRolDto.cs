using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.DTOs
{
    public class CambiarRolDto
    {
        [Required]
        [RegularExpression(
            "^(Usuario|Administrador)$",
            ErrorMessage = "El rol debe ser Usuario o Administrador.")]
        public string Rol { get; set; } = string.Empty;
    }
}
