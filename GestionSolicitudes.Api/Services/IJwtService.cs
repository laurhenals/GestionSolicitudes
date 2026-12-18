using GestionSolicitudes.Api.Models;

namespace GestionSolicitudes.Api.Services
{
    public interface IJwtService
    {
        string GenerarToken(Usuario usuario, Guid sessionId);
    }
}
