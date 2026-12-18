using GestionSolicitudes.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GestionSolicitudes.Api.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerarToken(Usuario usuario, Guid sessionId)
        {
            var clave = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "No se encontró la clave JWT.");

            var emisor = _configuration["Jwt:Issuer"];
            var audiencia = _configuration["Jwt:Audience"];

            var duracion = int.Parse(
                _configuration["Jwt:ExpirationMinutes"] ?? "60");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol),
                new Claim("sid", sessionId.ToString())
            };

            var llave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(clave));

            var credenciales = new SigningCredentials(
                llave,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: emisor,
                audience: audiencia,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(duracion),
                signingCredentials: credenciales);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
