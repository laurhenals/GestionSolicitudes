using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using GestionSolicitudes.Api.Data;
using Microsoft.Extensions.DependencyInjection;

namespace GestionSolicitudes.Tests
{
    public class SolicitudesIntegrationTests
    {
        private HttpClient CrearClienteAutenticado(
            CustomWebApplicationFactory factory,
            string rol = "Usuario",
            int usuarioId = 1)
        {
            var client = factory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    TestAuthHandler.Token);

            client.DefaultRequestHeaders.Add("X-Test-Role", rol);
            client.DefaultRequestHeaders.Add(
                "X-Test-UserId",
                usuarioId.ToString());

            return client;
        }

        private async Task<int> CrearSolicitudAsync(HttpClient client)
        {
            var nuevaSolicitud = new
            {
                Titulo = "Solicitud de integración",
                Descripcion = "Prueba automatizada mediante HTTP",
                Estado = "Pendiente"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes",
                nuevaSolicitud);

            respuesta.EnsureSuccessStatusCode();

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            return documento.RootElement
                .GetProperty("id")
                .GetInt32();
        }

        private async Task<int> RegistrarUsuarioAsync(
            HttpClient client,
            string nombre,
            string email)
        {
            var usuario = new
            {
                Nombre = nombre,
                Email = email,
                Password = "PruebaUsuario123!"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Auth/registro",
                usuario);

            respuesta.EnsureSuccessStatusCode();

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            return documento.RootElement
                .GetProperty("id")
                .GetInt32();
        }

        [Fact]
        public async Task GetSolicitudes_SinToken_DebeRetornar401()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var respuesta = await client.GetAsync("/api/Solicitudes");

            Assert.Equal(
                HttpStatusCode.Unauthorized,
                respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitudes_DebeRetornar200()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory);

            var respuesta = await client.GetAsync("/api/Solicitudes");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostSolicitud_DebeCrearSolicitudYRetornar201()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory);

            var nuevaSolicitud = new
            {
                Titulo = "Solicitud de integración",
                Descripcion = "Prueba de creación mediante HTTP",
                Estado = "Pendiente"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes",
                nuevaSolicitud);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostSolicitud_DebeRetornar400CuandoLosDatosSonInvalidos()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory);

            var solicitudInvalida = new
            {
                Titulo = "",
                Descripcion = "",
                Estado = "Completada"
            };

            var respuesta = await client.PostAsJsonAsync(
                "/api/Solicitudes",
                solicitudInvalida);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitud_DebeRetornar404CuandoNoExiste()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory);

            var respuesta = await client.GetAsync("/api/Solicitudes/999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitud_DebeRetornar200CuandoExiste()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory);

            var id = await CrearSolicitudAsync(client);

            var respuesta = await client.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutSolicitud_DebeActualizarYRetornar204()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(
                factory,
                "Administrador");

            var id = await CrearSolicitudAsync(client);

            var solicitudActualizada = new
            {
                Titulo = "Solicitud actualizada",
                Descripcion = "Descripción modificada mediante HTTP",
                Estado = "En proceso"
            };

            var respuesta = await client.PutAsJsonAsync(
                $"/api/Solicitudes/{id}",
                solicitudActualizada);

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
            using var client = CrearClienteAutenticado(
                factory,
                "Administrador");

            var id = await CrearSolicitudAsync(client);

            var respuesta = await client.DeleteAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);

            var consulta = await client.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.NotFound, consulta.StatusCode);
        }

        [Fact]
        public async Task PutSolicitud_Usuario_DebeRetornar403()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory, "Usuario");

            var id = await CrearSolicitudAsync(client);

            var solicitudActualizada = new
            {
                Titulo = "Título actualizado",
                Descripcion = "Descripción actualizada",
                Estado = "En proceso"
            };

            var respuesta = await client.PutAsJsonAsync(
                $"/api/Solicitudes/{id}",
                solicitudActualizada);

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        }

        [Fact]
        public async Task DeleteSolicitud_Usuario_DebeRetornar403()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CrearClienteAutenticado(factory, "Usuario");

            var id = await CrearSolicitudAsync(client);

            var respuesta = await client.DeleteAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitudes_Usuario_DebeVerSoloSusSolicitudes()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteUsuario1 =
                CrearClienteAutenticado(factory, usuarioId: 1);

            using var clienteUsuario2 =
                CrearClienteAutenticado(factory, usuarioId: 2);

            await CrearSolicitudAsync(clienteUsuario1);
            await CrearSolicitudAsync(clienteUsuario2);

            var respuesta = await clienteUsuario1.GetAsync(
                "/api/Solicitudes");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            var solicitudes = documento.RootElement.EnumerateArray().ToList();

            Assert.Single(solicitudes);
        }

        [Fact]
        public async Task GetSolicitud_Usuario_DebeRetornar404CuandoEsAjena()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteUsuario1 =
                CrearClienteAutenticado(factory, usuarioId: 1);

            using var clienteUsuario2 =
                CrearClienteAutenticado(factory, usuarioId: 2);

            var id = await CrearSolicitudAsync(clienteUsuario1);

            var respuesta = await clienteUsuario2.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetSolicitudes_Administrador_DebeVerTodasLasSolicitudes()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteUsuario1 =
                CrearClienteAutenticado(factory, usuarioId: 1);

            using var clienteUsuario2 =
                CrearClienteAutenticado(factory, usuarioId: 2);

            using var clienteAdministrador =
                CrearClienteAutenticado(
                    factory,
                    "Administrador",
                    usuarioId: 3);

            await CrearSolicitudAsync(clienteUsuario1);
            await CrearSolicitudAsync(clienteUsuario2);

            var respuesta = await clienteAdministrador.GetAsync(
                "/api/Solicitudes");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            var solicitudes = documento.RootElement.EnumerateArray().ToList();

            Assert.Equal(2, solicitudes.Count);
        }

        [Fact]
        public async Task PostSolicitud_DebeAsignarPropietarioDesdeToken()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteUsuario2 =
                CrearClienteAutenticado(factory, usuarioId: 2);

            using var clienteUsuario1 =
                CrearClienteAutenticado(factory, usuarioId: 1);

            var solicitudConPropietarioManipulado = new
            {
                Titulo = "Solicitud de prueba de seguridad",
                Descripcion = "Intento de manipular el propietario",
                Estado = "Pendiente",
                UsuarioId = 1
            };

            var respuesta = await clienteUsuario2.PostAsJsonAsync(
                "/api/Solicitudes",
                solicitudConPropietarioManipulado);

            Assert.Equal(
                HttpStatusCode.Created,
                respuesta.StatusCode);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var documento = JsonDocument.Parse(contenido);

            var id = documento.RootElement
                .GetProperty("id")
                .GetInt32();

            var consultaUsuario1 = await clienteUsuario1.GetAsync(
                $"/api/Solicitudes/{id}");

            var consultaUsuario2 = await clienteUsuario2.GetAsync(
                $"/api/Solicitudes/{id}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                consultaUsuario1.StatusCode);

            Assert.Equal(
                HttpStatusCode.OK,
                consultaUsuario2.StatusCode);
        }


        [Fact]
        public async Task CambiarRol_Administrador_DebeCambiarRolYRetornar200()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteRegistro = CrearClienteAutenticado(factory);

            var administradorId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Prueba",
                "admin@pruebas.com");

            var usuarioId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Usuario Prueba",
                "usuario@pruebas.com");

            using var clienteAdmin = CrearClienteAutenticado(
                factory,
                "Administrador",
                administradorId);

            var respuesta = await clienteAdmin.PutAsJsonAsync(
                $"/api/Auth/usuarios/{usuarioId}/rol",
                new { Rol = "Administrador" });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }

        [Fact]
        public async Task CambiarRol_Usuario_DebeRetornar403()
        {
            using var factory = new CustomWebApplicationFactory();

            using var client = CrearClienteAutenticado(
                factory,
                "Usuario",
                usuarioId: 1);

            var respuesta = await client.PutAsJsonAsync(
                "/api/Auth/usuarios/2/rol",
                new { Rol = "Administrador" });

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        }

        [Fact]
        public async Task CambiarRol_PropioUsuario_DebeRetornar400()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteRegistro = CrearClienteAutenticado(factory);

            var usuarioId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Prueba",
                "admin@pruebas.com");

            using var clienteAdmin = CrearClienteAutenticado(
                factory,
                "Administrador",
                usuarioId);

            var respuesta = await clienteAdmin.PutAsJsonAsync(
                $"/api/Auth/usuarios/{usuarioId}/rol",
                new { Rol = "Usuario" });

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task CambiarRol_UsuarioInexistente_DebeRetornar404()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteRegistro = CrearClienteAutenticado(factory);

            var administradorId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Prueba",
                "admin@pruebas.com");

            using var clienteAdmin = CrearClienteAutenticado(
                factory,
                "Administrador",
                administradorId);

            var respuesta = await clienteAdmin.PutAsJsonAsync(
                "/api/Auth/usuarios/99999/rol",
                new { Rol = "Usuario" });

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task CambiarRol_RolInvalido_DebeRetornar400()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteRegistro = CrearClienteAutenticado(factory);

            var administradorId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Prueba",
                "admin@pruebas.com");

            var usuarioId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Usuario Prueba",
                "usuario@pruebas.com");

            using var clienteAdmin = CrearClienteAutenticado(
                factory,
                "Administrador",
                administradorId);

            var respuesta = await clienteAdmin.PutAsJsonAsync(
                $"/api/Auth/usuarios/{usuarioId}/rol",
                new { Rol = "SuperAdministrador" });

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task CambiarRol_UltimoAdministrador_DebeRetornar400()
        {
            using var factory = new CustomWebApplicationFactory();

            using var clienteRegistro = CrearClienteAutenticado(factory);

            var ultimoAdministradorId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Principal",
                "admin1@pruebas.com");

            var administradorSolicitanteId = await RegistrarUsuarioAsync(
                clienteRegistro,
                "Administrador Solicitante",
                "admin2@pruebas.com");

            // Dejamos un único administrador en la base de datos.
            using (var scope = factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var usuario = await context.Usuarios.FindAsync(
                    ultimoAdministradorId);

                Assert.NotNull(usuario);

                usuario.Rol = "Administrador";

                await context.SaveChangesAsync();
            }

            using var clienteAdmin = CrearClienteAutenticado(
                factory,
                "Administrador",
                administradorSolicitanteId);

            var respuesta = await clienteAdmin.PutAsJsonAsync(
                $"/api/Auth/usuarios/{ultimoAdministradorId}/rol",
                new { Rol = "Usuario" });

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

    }
}
