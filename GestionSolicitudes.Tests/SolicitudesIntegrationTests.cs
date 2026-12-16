
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace GestionSolicitudes.Tests
{
    public class SolicitudesIntegrationTests
    {
        private async Task<int> CrearSolicitudAsync(HttpClient client)
        {
            var nuevaSolicitud = new
            {
                Titulo = "Solicitud de integración",
                Descripcion = "Prueba automatizada mediante HTTP",
                Estado = "Pendiente"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes", nuevaSolicitud);

            respuesta.EnsureSuccessStatusCode();

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            return documento.RootElement
                .GetProperty("id")
                .GetInt32();
        }

        [Fact]
        public async Task GetSolicitudes_DebeRetornar200()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var respuesta = await client.GetAsync("/api/Solicitudes");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostSolicitud_DebeCrearSolicitudYRetornar201()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var nuevaSolicitud = new
            {
                Titulo = "Solicitud de integración",
                Descripcion = "Prueba de creación mediante HTTP",
                Estado = "Pendiente"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes", nuevaSolicitud);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostSolicitud_DebeRetornar400CuandoLosDatosSonInvalidos()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var solicitudInvalida = new
            {
                Titulo = "",
                Descripcion = "",
                Estado = "Completada"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes", solicitudInvalida);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitud_DebeRetornar404CuandoNoExiste()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var respuesta = await client.GetAsync("/api/Solicitudes/999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitud_DebeRetornar200CuandoExiste()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var id = await CrearSolicitudAsync(client);

            var respuesta = await client.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutSolicitud_DebeActualizarYRetornar204()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var id = await CrearSolicitudAsync(client);

            var solicitudActualizada = new
            {
                Titulo = "Solicitud actualizada",
                Descripcion = "Descripción modificada mediante HTTP",
                Estado = "En proceso"
            };

            var respuesta = await client.PutAsJsonAsync(
                $"/api/Solicitudes/{id}", solicitudActualizada);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);

            var consulta = await client.GetAsync(
                $"/api/Solicitudes/{id}");

            var contenido = await consulta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            Assert.Equal(
                "Solicitud actualizada",
                documento.RootElement.GetProperty("titulo").GetString());

            Assert.Equal(
                "En proceso",
                documento.RootElement.GetProperty("estado").GetString());
        }

        [Fact]
        public async Task DeleteSolicitud_DebeEliminarYRetornar204()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var id = await CrearSolicitudAsync(client);

            var respuesta = await client.DeleteAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);

            var consulta = await client.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.NotFound, consulta.StatusCode);
        }
    }
}
