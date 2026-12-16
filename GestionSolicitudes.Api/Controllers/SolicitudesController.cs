
using GestionSolicitudes.Api.DTOs;
using GestionSolicitudes.Api.Models;
using GestionSolicitudes.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionSolicitudes.Api.Controllers
{
    /// <summary>
    /// Gestiona las solicitudes registradas en el sistema.
    /// </summary>
    /// <remarks>
    /// Permite consultar, crear, actualizar y eliminar solicitudes.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _solicitudService;

        public SolicitudesController(ISolicitudService solicitudService)
        {
            _solicitudService = solicitudService;
        }

        /// <summary>
        /// Obtiene todas las solicitudes registradas.
        /// </summary>
        /// <returns>Lista de solicitudes.</returns>
        /// <response code="200">Solicitudes obtenidas correctamente.</response>
        [ProducesResponseType(typeof(List<SolicitudRespuestaDto>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> ObtenerSolicitudes()
        {
            var solicitudes = await _solicitudService.ObtenerTodasAsync();

            var respuesta = solicitudes.Select(s => new SolicitudRespuestaDto
            {
                Id = s.Id,
                Titulo = s.Titulo,
                Descripcion = s.Descripcion,
                Estado = s.Estado,
                FechaCreacion = s.FechaCreacion
            }).ToList();

            return Ok(respuesta);
        }
        /// <summary>
        /// Obtiene una solicitud específica por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <returns>La solicitud encontrada.</returns>
        /// <response code="200">Solicitud encontrada correctamente.</response>
        /// <response code="404">La solicitud no existe.</response>
        [ProducesResponseType(typeof(SolicitudRespuestaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var solicitud = await _solicitudService.ObtenerPorIdAsync(id);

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
        /// <summary>
        /// Registra una nueva solicitud.
        /// </summary>
        /// <param name="dto">Datos necesarios para crear la solicitud.</param>
        /// <returns>La solicitud creada con su identificador y fecha de creación.</returns>
        /// <response code="201">Solicitud creada correctamente.</response>
        /// <response code="400">Los datos enviados no cumplen las validaciones.</response>
        [ProducesResponseType(typeof(SolicitudRespuestaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> Crear(CrearSolicitudDto dto)
        {
            var solicitud = new Solicitud
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado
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
                respuesta
            );
        }
        /// <summary>
        /// Actualiza los datos de una solicitud existente.
        /// </summary>
        /// <param name="id">Identificador de la solicitud que se actualizará.</param>
        /// <param name="dto">Nuevos datos de la solicitud.</param>
        /// <returns>Resultado de la actualización.</returns>
        /// <response code="204">Solicitud actualizada correctamente.</response>
        /// <response code="400">Los datos enviados no cumplen las validaciones.</response>
        /// <response code="404">La solicitud no existe.</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

            var actualizado = await _solicitudService.ActualizarAsync(solicitud);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "La solicitud no existe."
                });
            }

            return NoContent();
        }
        /// <summary>
        /// Elimina una solicitud existente.
        /// </summary>
        /// <param name="id">Identificador de la solicitud que se eliminará.</param>
        /// <returns>Resultado de la eliminación.</returns>
        /// <response code="204">Solicitud eliminada correctamente.</response>
        /// <response code="404">La solicitud no existe.</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _solicitudService.EliminarAsync(id);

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
