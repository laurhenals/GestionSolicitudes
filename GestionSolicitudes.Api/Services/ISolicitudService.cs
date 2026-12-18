using GestionSolicitudes.Api.Models;

namespace GestionSolicitudes.Api.Services
{
    public interface ISolicitudService
    {
        Task<List<Solicitud>> ObtenerTodasAsync(int? usuarioId);

        Task<Solicitud?> ObtenerPorIdAsync(int id, int? usuarioId);

        Task CrearAsync(Solicitud solicitud);

        Task<bool> ActualizarAsync(Solicitud solicitud);

        Task<bool> EliminarAsync(int id);
    }
}
