
using GestionSolicitudes.Api.Data;
using GestionSolicitudes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSolicitudes.Api.Services
{
    public class SolicitudService : ISolicitudService
    {
        private readonly ApplicationDbContext _context;

        public SolicitudService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Solicitud>> ObtenerTodasAsync(int? usuarioId)
        {
            var consulta = _context.Solicitudes.AsQueryable();

            if (usuarioId.HasValue)
            {
                consulta = consulta.Where(
                    s => s.UsuarioId == usuarioId.Value);
            }

            return await consulta.ToListAsync();
        }

        public async Task<Solicitud?> ObtenerPorIdAsync(
            int id,
            int? usuarioId)
        {
            var consulta = _context.Solicitudes.AsQueryable();

            if (usuarioId.HasValue)
            {
                consulta = consulta.Where(
                    s => s.UsuarioId == usuarioId.Value);
            }

            return await consulta.FirstOrDefaultAsync(
                s => s.Id == id);
        }

        public async Task CrearAsync(Solicitud solicitud)
        {
            solicitud.FechaCreacion = DateTime.UtcNow;

            await _context.Solicitudes.AddAsync(solicitud);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ActualizarAsync(Solicitud solicitud)
        {
            var solicitudExistente =
                await ObtenerPorIdAsync(solicitud.Id, null);

            if (solicitudExistente == null)
            {
                return false;
            }

            solicitudExistente.Titulo = solicitud.Titulo;
            solicitudExistente.Descripcion = solicitud.Descripcion;
            solicitudExistente.Estado = solicitud.Estado;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var solicitud = await ObtenerPorIdAsync(id, null);

            if (solicitud == null)
            {
                return false;
            }

            _context.Solicitudes.Remove(solicitud);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
