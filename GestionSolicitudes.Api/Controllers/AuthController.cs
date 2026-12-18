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

        public AuthController(
            IAuthService authService,
            IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Registra un nuevo usuario con rol Usuario.
        /// </summary>
        [HttpPost("registro")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Registrar(
            RegistrarUsuarioDto dto)
        {
            var usuario = await _authService.RegistrarAsync(dto);

            if (usuario == null)
            {
                return Conflict(new
                {
                    mensaje = "El correo electrónico ya está registrado."
                });
            }

            return Created(
                $"/api/usuarios/{usuario.Id}",
                new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Rol,
                    usuario.FechaCreacion
                });
        }

        /// <summary>
        /// Autentica un usuario y genera un token JWT.
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var usuario = await _authService.AutenticarAsync(dto);

            if (usuario == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo electrónico o contraseña incorrectos."
                });
            }

            var token = _jwtService.GenerarToken(usuario);

            return Ok(new
            {
                token,
                usuario = new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Rol
                }
            });
        }

        /// <summary>
        /// Cambia el rol de un usuario. Solo administradores.
        /// </summary>
        [Authorize(Roles = "Administrador")]
        [HttpPut("usuarios/{id}/rol")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarRol(
            int id,
            CambiarRolDto dto)
        {
            var administradorIdTexto =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(
                administradorIdTexto,
                out var administradorId))
            {
                return Unauthorized();
            }

            var resultado = await _authService.CambiarRolAsync(
                id,
                administradorId,
                dto.Rol);

            switch (resultado)
            {
                case CambiarRolResultado.Exitoso:
                    return Ok(new
                    {
                        mensaje = "El rol se actualizó correctamente."
                    });

                case CambiarRolResultado.UsuarioNoEncontrado:
                    return NotFound(new
                    {
                        mensaje = "El usuario no existe."
                    });

                case CambiarRolResultado.NoPuedeCambiarSuPropioRol:
                    return BadRequest(new
                    {
                        mensaje = "No puedes cambiar tu propio rol."
                    });

                case CambiarRolResultado.UltimoAdministrador:
                    return BadRequest(new
                    {
                        mensaje = "No puedes quitar el rol al último administrador."
                    });

                default:
                    return BadRequest();
            }
        }
    }
}
