using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.Models
{
    public class Solicitud
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public string Estado { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        // Usuario propietario de la solicitud
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }
    }
}
