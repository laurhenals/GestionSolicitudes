namespace GestionSolicitudes.Api.DTOs
{
    public class AuthTokenResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;

        public DateTime RefreshTokenExpiresAt { get; set; }

        public object Usuario { get; set; } = new { };
    }
}
