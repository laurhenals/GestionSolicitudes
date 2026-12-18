using GestionSolicitudes.Api.DTOs;
using GestionSolicitudes.Api.Models;

namespace GestionSolicitudes.Api.Services
{
    public interface IAuthService
    {
        Task<Usuario?> RegistrarAsync(RegistrarUsuarioDto dto);

        Task<Usuario?> AutenticarAsync(LoginDto dto);

        Task<CambiarRolResultado> CambiarRolAsync(
            int usuarioId,
            int administradorId,
            string nuevoRol);

        Task<RefreshTokenResult> CrearSesionAsync(int usuarioId);

        Task<RefreshTokenResult> RenovarSesionAsync(string refreshToken);

        Task RevocarSesionAsync(string refreshToken);
    }
}
