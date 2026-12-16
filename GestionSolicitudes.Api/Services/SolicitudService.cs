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

        public async Task<List<Solicitud>> ObtenerTodasAsync()
        {
            return await _context.Solicitudes.ToListAsync();
        }

        public async Task<Solicitud?> ObtenerPorIdAsync(int id)
        {
            return await _context.Solicitudes
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task CrearAsync(Solicitud solicitud)
        {
            solicitud.FechaCreacion = DateTime.UtcNow;

            await _context.Solicitudes.AddAsync(solicitud);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ActualizarAsync(Solicitud solicitud)
        {
            var solicitudExistente = await ObtenerPorIdAsync(solicitud.Id);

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
            var solicitud = await ObtenerPorIdAsync(id);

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