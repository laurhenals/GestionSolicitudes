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

        public AuthService(
            ApplicationDbContext context,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<Usuario?> RegistrarAsync(
            RegistrarUsuarioDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var usuarioExistente = await _context.Usuarios
                .AnyAsync(u => u.Email == email);

            if (usuarioExistente)
            {
                return null;
            }

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Email = email,
                Rol = "Usuario",
                FechaCreacion = DateTime.UtcNow
            };

            usuario.PasswordHash = _passwordHasher.HashPassword(
                usuario,
                dto.Password);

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
            {
                return null;
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                dto.Password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return usuario;
        }

        public async Task<CambiarRolResultado> CambiarRolAsync(
            int usuarioId,
            int administradorId,
            string nuevoRol)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
            {
                return CambiarRolResultado.UsuarioNoEncontrado;
            }

            if (usuarioId == administradorId)
            {
                return CambiarRolResultado.NoPuedeCambiarSuPropioRol;
            }

            if (nuevoRol == "Usuario" &&
                usuario.Rol == "Administrador")
            {
                var cantidadAdministradores = await _context.Usuarios
                    .CountAsync(u => u.Rol == "Administrador");

                if (cantidadAdministradores <= 1)
                {
                    return CambiarRolResultado.UltimoAdministrador;
                }
            }

            usuario.Rol = nuevoRol;

            await _context.SaveChangesAsync();

            return CambiarRolResultado.Exitoso;
        }
    }
}
