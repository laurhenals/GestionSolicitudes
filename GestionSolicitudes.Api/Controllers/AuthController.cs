using GestionSolicitudes.Api.DTOs;
using GestionSolicitudes.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestionSolicitudes.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;

        public AuthController(IAuthService authService, IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        [HttpPost("registro")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Registrar(RegistrarUsuarioDto dto)
        {
            var usuario = await _authService.RegistrarAsync(dto);
            if (usuario == null)
                return Conflict(new { mensaje = "El correo electrónico ya está registrado." });

            return Created($"/api/usuarios/{usuario.Id}", new
            {
                usuario.Id, usuario.Nombre, usuario.Email, usuario.Rol, usuario.FechaCreacion
            });
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var usuario = await _authService.AutenticarAsync(dto);
            if (usuario == null)
                return Unauthorized(new { mensaje = "Correo electrónico o contraseña incorrectos." });

            var sesion = await _authService.CrearSesionAsync(usuario.Id);
            if (sesion.Status != RefreshTokenStatus.Success || sesion.RefreshToken == null)
                return Unauthorized();

            return Ok(new
            {
                token = _jwtService.GenerarToken(usuario, sesion.SessionId),
                refreshToken = sesion.RefreshToken,
                refreshTokenExpiresAt = sesion.ExpiresAt,
                usuario = new { usuario.Id, usuario.Nombre, usuario.Email, usuario.Rol }
            });
        }

        [HttpPost("refresh")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(RefreshTokenDto dto)
        {
            var resultado = await _authService.RenovarSesionAsync(dto.RefreshToken);

            if (resultado.Status != RefreshTokenStatus.Success ||
                resultado.Usuario == null ||
                resultado.RefreshToken == null)
            {
                return Unauthorized(new
                {
                    mensaje = resultado.Status == RefreshTokenStatus.ReuseDetected
                        ? "Se detectó la reutilización de un refresh token. La sesión fue revocada."
                        : "El refresh token no es válido, expiró o fue revocado."
                });
            }

            return Ok(new
            {
                token = _jwtService.GenerarToken(resultado.Usuario, resultado.SessionId),
                refreshToken = resultado.RefreshToken,
                refreshTokenExpiresAt = resultado.ExpiresAt
            });
        }

        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(RefreshTokenDto dto)
        {
            await _authService.RevocarSesionAsync(dto.RefreshToken);
            return NoContent();
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("usuarios/{id}/rol")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarRol(int id, CambiarRolDto dto)
        {
            var administradorIdTexto = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(administradorIdTexto, out var administradorId))
                return Unauthorized();

            var resultado = await _authService.CambiarRolAsync(id, administradorId, dto.Rol);

            return resultado switch
            {
                CambiarRolResultado.Exitoso => Ok(new { mensaje = "El rol se actualizó correctamente." }),
                CambiarRolResultado.UsuarioNoEncontrado => NotFound(new { mensaje = "El usuario no existe." }),
                CambiarRolResultado.NoPuedeCambiarSuPropioRol => BadRequest(new { mensaje = "No puedes cambiar tu propio rol." }),
                CambiarRolResultado.UltimoAdministrador => BadRequest(new { mensaje = "No puedes quitar el rol al último administrador." }),
                _ => BadRequest()
            };
        }
    }
}
