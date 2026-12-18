using System.ComponentModel.DataAnnotations;

namespace GestionSolicitudes.Api.Models
{
    public class RefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int UsuarioId { get; set; }

        public Guid SessionId { get; set; }

        [Required]
        [StringLength(64)]
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        [StringLength(64)]
        public string? ReplacedByTokenHash { get; set; }

        // Concurrency token: prevents two simultaneous rotations from both succeeding.
        public int Version { get; set; }
    }
}
