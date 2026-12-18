using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace GestionSolicitudes.Tests
{
    public class RefreshTokenIntegrationTests
    {
        private static async Task<string> RegistrarEIniciarSesionAsync(HttpClient client, string email)
        {
            var registro = await client.PostAsJsonAsync("/api/Auth/registro", new
            {
                Nombre = "Usuario Sesiones",
                Email = email,
                Password = "PruebaUsuario123!"
            });
            registro.EnsureSuccessStatusCode();

            var login = await client.PostAsJsonAsync("/api/Auth/login", new
            {
                Email = email,
                Password = "PruebaUsuario123!"
            });
            login.EnsureSuccessStatusCode();

            var body = await login.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(body);
            return json.RootElement.GetProperty("refreshToken").GetString()!;
        }

        [Fact]
        public async Task Refresh_DebeRotarElTokenAnterior()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var refreshOriginal = await RegistrarEIniciarSesionAsync(client, "refresh1@pruebas.com");

            var renovacion = await client.PostAsJsonAsync(
                "/api/Auth/refresh",
                new { RefreshToken = refreshOriginal });

            Assert.Equal(HttpStatusCode.OK, renovacion.StatusCode);

            var body = await renovacion.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(body);
            var refreshNuevo = json.RootElement.GetProperty("refreshToken").GetString();

            Assert.False(string.IsNullOrWhiteSpace(refreshNuevo));
            Assert.NotEqual(refreshOriginal, refreshNuevo);

            var reutilizacion = await client.PostAsJsonAsync(
                "/api/Auth/refresh",
                new { RefreshToken = refreshOriginal });

            Assert.Equal(HttpStatusCode.Unauthorized, reutilizacion.StatusCode);

            var intentoConNuevo = await client.PostAsJsonAsync(
                "/api/Auth/refresh",
                new { RefreshToken = refreshNuevo });

            Assert.Equal(HttpStatusCode.Unauthorized, intentoConNuevo.StatusCode);
        }

        [Fact]
        public async Task Logout_DebeRevocarLaSesionCompleta()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var refresh = await RegistrarEIniciarSesionAsync(client, "logout@pruebas.com");

            var logout = await client.PostAsJsonAsync(
                "/api/Auth/logout",
                new { RefreshToken = refresh });

            Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

            var renovacion = await client.PostAsJsonAsync(
                "/api/Auth/refresh",
                new { RefreshToken = refresh });

            Assert.Equal(HttpStatusCode.Unauthorized, renovacion.StatusCode);
        }

        [Fact]
        public async Task Refresh_ConTokenDesconocido_DebeRetornar401()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var respuesta = await client.PostAsJsonAsync(
                "/api/Auth/refresh",
                new { RefreshToken = "token-inexistente" });

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }
    }
}
