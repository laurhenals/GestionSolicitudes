using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.DTOs
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
