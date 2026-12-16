using GestionSolicitudes.Api.Models;

namespace GestionSolicitudes.Api.Services
{
    public interface ISolicitudService
    {
        Task<List<Solicitud>> ObtenerTodasAsync();

        Task<Solicitud?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Solicitud solicitud);

        Task<bool> ActualizarAsync(Solicitud solicitud);

        Task<bool> EliminarAsync(int id);
    }
}
