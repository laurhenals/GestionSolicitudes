using GestionSolicitudes.Api.DTOs;
using GestionSolicitudes.Api.Models;
using GestionSolicitudes.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestionSolicitudes.Api.Controllers
{
    /// <summary>
    /// Gestiona las solicitudes registradas en el sistema.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _solicitudService;

        public SolicitudesController(ISolicitudService solicitudService)
        {
            _solicitudService = solicitudService;
        }

        private bool IntentarObtenerUsuarioId(out int usuarioId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out usuarioId);
        }

        [ProducesResponseType(
            typeof(List<SolicitudRespuestaDto>),
            StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> ObtenerSolicitudes()
        {
            if (!IntentarObtenerUsuarioId(out var usuarioId))
            {
                return Unauthorized();
            }

            int? filtroUsuarioId =
                User.IsInRole("Administrador") ? null : usuarioId;

            var solicitudes =
                await _solicitudService.ObtenerTodasAsync(filtroUsuarioId);

            var respuesta = solicitudes.Select(s =>
                new SolicitudRespuestaDto
                {
                    Id = s.Id,
                    Titulo = s.Titulo,
                    Descripcion = s.Descripcion,
                    Estado = s.Estado,
                    FechaCreacion = s.FechaCreacion
                }).ToList();

            return Ok(respuesta);
        }

        [ProducesResponseType(
            typeof(SolicitudRespuestaDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            if (!IntentarObtenerUsuarioId(out var usuarioId))
            {
                return Unauthorized();
            }

            int? filtroUsuarioId =
                User.IsInRole("Administrador") ? null : usuarioId;

            var solicitud = await _solicitudService.ObtenerPorIdAsync(
                id,
                filtroUsuarioId);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }

            var respuesta = new SolicitudRespuestaDto
            {
                Id = solicitud.Id,
                Titulo = solicitud.Titulo,
                Descripcion = solicitud.Descripcion,
                Estado = solicitud.Estado,
                FechaCreacion = solicitud.FechaCreacion
            };

            return Ok(respuesta);
        }

        [ProducesResponseType(
            typeof(SolicitudRespuestaDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> Crear(CrearSolicitudDto dto)
        {
            if (!IntentarObtenerUsuarioId(out var usuarioId))
            {
                return Unauthorized();
            }

            var solicitud = new Solicitud
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado,
                UsuarioId = usuarioId
            };

            await _solicitudService.CrearAsync(solicitud);

            var respuesta = new SolicitudRespuestaDto
            {
                Id = solicitud.Id,
                Titulo = solicitud.Titulo,
                Descripcion = solicitud.Descripcion,
                Estado = solicitud.Estado,
                FechaCreacion = solicitud.FechaCreacion
            };

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = solicitud.Id },
                respuesta);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id,
            ActualizarSolicitudDto dto)
        {
            var solicitud = new Solicitud
            {
                Id = id,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado
            };

            var actualizado =
                await _solicitudService.ActualizarAsync(solicitud);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }

            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado =
                await _solicitudService.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }

            return NoContent();
        }
    }
}
