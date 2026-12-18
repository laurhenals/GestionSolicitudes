
using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } = "Usuario";

        public DateTime FechaCreacion { get; set; }
            = DateTime.UtcNow;
    }
}
