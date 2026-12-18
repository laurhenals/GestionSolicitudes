using GestionSolicitudes.Api.Models;

namespace GestionSolicitudes.Api.Services
{
    public enum RefreshTokenStatus
    {
        Success,
        Invalid,
        Expired,
        ReuseDetected
    }

    public class RefreshTokenResult
    {
        public RefreshTokenStatus Status { get; init; }

        public Usuario? Usuario { get; init; }

        public string? RefreshToken { get; init; }

        public Guid SessionId { get; init; }

        public DateTime ExpiresAt { get; init; }
    }
}
