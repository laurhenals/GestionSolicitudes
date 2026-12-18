using System.Security.Cryptography;
using System.Text;
using GestionSolicitudes.Api.Data;
using GestionSolicitudes.Api.DTOs;
using GestionSolicitudes.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionSolicitudes.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            ApplicationDbContext context,
            IPasswordHasher<Usuario> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<Usuario?> RegistrarAsync(RegistrarUsuarioDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _context.Usuarios.AnyAsync(u => u.Email == email))
                return null;

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Email = email,
                Rol = "Usuario",
                FechaCreacion = DateTime.UtcNow
            };

            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario?> AutenticarAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
                return null;

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario, usuario.PasswordHash, dto.Password);

            if (resultado == PasswordVerificationResult.Failed)
                return null;

            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);
                await _context.SaveChangesAsync();
            }

            return usuario;
        }

        public async Task<CambiarRolResultado> CambiarRolAsync(
            int usuarioId, int administradorId, string nuevoRol)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
                return CambiarRolResultado.UsuarioNoEncontrado;

            if (usuarioId == administradorId)
                return CambiarRolResultado.NoPuedeCambiarSuPropioRol;

            if (nuevoRol == "Usuario" && usuario.Rol == "Administrador")
            {
                var cantidadAdministradores = await _context.Usuarios
                    .CountAsync(u => u.Rol == "Administrador");

                if (cantidadAdministradores <= 1)
                    return CambiarRolResultado.UltimoAdministrador;
            }

            usuario.Rol = nuevoRol;
            await _context.SaveChangesAsync();
            return CambiarRolResultado.Exitoso;
        }

        public async Task<RefreshTokenResult> CrearSesionAsync(int usuarioId)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                return new RefreshTokenResult { Status = RefreshTokenStatus.Invalid };

            var sessionId = Guid.NewGuid();
            var rawToken = CrearTokenAleatorio();
            var expiresAt = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7"));

            _context.RefreshTokens.Add(new RefreshToken
            {
                UsuarioId = usuarioId,
                SessionId = sessionId,
                TokenHash = CalcularHash(rawToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            });

            await _context.SaveChangesAsync();

            return new RefreshTokenResult
            {
                Status = RefreshTokenStatus.Success,
                Usuario = usuario,
                RefreshToken = rawToken,
                SessionId = sessionId,
                ExpiresAt = expiresAt
            };
        }

        public async Task<RefreshTokenResult> RenovarSesionAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return new RefreshTokenResult { Status = RefreshTokenStatus.Invalid };

            var hash = CalcularHash(refreshToken);
            var actual = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hash);

            if (actual == null)
                return new RefreshTokenResult { Status = RefreshTokenStatus.Invalid };

            if (actual.RevokedAt != null)
            {
                await RevocarFamiliaAsync(actual.SessionId);
                return new RefreshTokenResult
                {
                    Status = RefreshTokenStatus.ReuseDetected,
                    SessionId = actual.SessionId
                };
            }

            if (actual.ExpiresAt <= DateTime.UtcNow)
            {
                actual.RevokedAt = DateTime.UtcNow;
                actual.Version++;
                await _context.SaveChangesAsync();

                return new RefreshTokenResult
                {
                    Status = RefreshTokenStatus.Expired,
                    SessionId = actual.SessionId
                };
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == actual.UsuarioId);

            if (usuario == null)
                return new RefreshTokenResult { Status = RefreshTokenStatus.Invalid };

            var nuevoToken = CrearTokenAleatorio();
            var nuevoHash = CalcularHash(nuevoToken);
            var expiresAt = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7"));

            actual.RevokedAt = DateTime.UtcNow;
            actual.ReplacedByTokenHash = nuevoHash;
            actual.Version++;

            _context.RefreshTokens.Add(new RefreshToken
            {
                UsuarioId = actual.UsuarioId,
                SessionId = actual.SessionId,
                TokenHash = nuevoHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            });

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                _context.ChangeTracker.Clear();
                await RevocarFamiliaAsync(actual.SessionId);
                return new RefreshTokenResult
                {
                    Status = RefreshTokenStatus.ReuseDetected,
                    SessionId = actual.SessionId
                };
            }

            return new RefreshTokenResult
            {
                Status = RefreshTokenStatus.Success,
                Usuario = usuario,
                RefreshToken = nuevoToken,
                SessionId = actual.SessionId,
                ExpiresAt = expiresAt
            };
        }

        public async Task RevocarSesionAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return;

            var hash = CalcularHash(refreshToken);
            var token = await _context.RefreshTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TokenHash == hash);

            if (token != null)
                await RevocarFamiliaAsync(token.SessionId);
        }

        private async Task RevocarFamiliaAsync(Guid sessionId)
        {
            var tokens = await _context.RefreshTokens
                .Where(t => t.SessionId == sessionId && t.RevokedAt == null)
                .ToListAsync();

            var now = DateTime.UtcNow;
            foreach (var token in tokens)
            {
                token.RevokedAt = now;
                token.Version++;
            }

            if (tokens.Count > 0)
                await _context.SaveChangesAsync();
        }

        private static string CrearTokenAleatorio()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        private static string CalcularHash(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }
}
