using GestionSolicitudes.Api.Data;
using GestionSolicitudes.Api.Models;
using GestionSolicitudes.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace GestionSolicitudes.Tests
{
    public class SolicitudServiceTests
    {
        private ApplicationDbContext CrearContexto()
        {
            var opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(opciones);
        }

        [Fact]
        public async Task CrearAsync_DebeGuardarSolicitudEnBaseDeDatos()
        {
            using var context = CrearContexto();
            var servicio = new SolicitudService(context);

            var solicitud = new Solicitud
            {
                Titulo = "Solicitud de prueba",
                Descripcion = "Prueba automatizada del servicio",
                Estado = "Pendiente"
            };

            await servicio.CrearAsync(solicitud);

            var resultado = await context.Solicitudes.FirstOrDefaultAsync();

            Assert.NotNull(resultado);
            Assert.Equal("Solicitud de prueba", resultado.Titulo);
            Assert.Equal("Prueba automatizada del servicio", resultado.Descripcion);
            Assert.Equal("Pendiente", resultado.Estado);
            Assert.True(solicitud.Id > 0);
        }

        [Fact]
        public async Task ObtenerTodasAsync_DebeDevolverTodasLasSolicitudes()
        {
            using var context = CrearContexto();

            context.Solicitudes.AddRange(
                new Solicitud
                {
                    Titulo = "Solicitud 1",
                    Descripcion = "Descripción 1",
                    Estado = "Pendiente"
                },
                new Solicitud
                {
                    Titulo = "Solicitud 2",
                    Descripcion = "Descripción 2",
                    Estado = "Finalizada"
                });

            await context.SaveChangesAsync();

            var servicio = new SolicitudService(context);

            var resultado = await servicio.ObtenerTodasAsync(null);

            Assert.Equal(2, resultado.Count);
        }

        [Fact]
        public async Task ObtenerPorIdAsync_DebeDevolverSolicitudExistente()
        {
            using var context = CrearContexto();

            var solicitud = new Solicitud
            {
                Titulo = "Solicitud existente",
                Descripcion = "Descripción",
                Estado = "Pendiente"
            };

            context.Solicitudes.Add(solicitud);
            await context.SaveChangesAsync();

            var servicio = new SolicitudService(context);

            var resultado = await servicio.ObtenerPorIdAsync(
                solicitud.Id,
                null);

            Assert.NotNull(resultado);
            Assert.Equal(solicitud.Id, resultado.Id);
            Assert.Equal("Solicitud existente", resultado.Titulo);
        }

        [Fact]
        public async Task ObtenerPorIdAsync_DebeDevolverNullCuandoNoExiste()
        {
            using var context = CrearContexto();
            var servicio = new SolicitudService(context);

            var resultado = await servicio.ObtenerPorIdAsync(999, null);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ActualizarAsync_DebeModificarSolicitudExistente()
        {
            using var context = CrearContexto();

            var solicitud = new Solicitud
            {
                Titulo = "Título original",
                Descripcion = "Descripción original",
                Estado = "Pendiente"
            };

            context.Solicitudes.Add(solicitud);
            await context.SaveChangesAsync();

            var servicio = new SolicitudService(context);

            var solicitudActualizada = new Solicitud
            {
                Id = solicitud.Id,
                Titulo = "Título actualizado",
                Descripcion = "Descripción actualizada",
                Estado = "En proceso"
            };

            var resultado = await servicio.ActualizarAsync(solicitudActualizada);

            var registro = await context.Solicitudes
                .FirstOrDefaultAsync(s => s.Id == solicitud.Id);

            Assert.True(resultado);
            Assert.NotNull(registro);
            Assert.Equal("Título actualizado", registro.Titulo);
            Assert.Equal("Descripción actualizada", registro.Descripcion);
            Assert.Equal("En proceso", registro.Estado);
        }

        [Fact]
        public async Task EliminarAsync_DebeEliminarSolicitudExistente()
        {
            using var context = CrearContexto();

            var solicitud = new Solicitud
            {
                Titulo = "Solicitud para eliminar",
                Descripcion = "Descripción",
                Estado = "Pendiente"
            };

            context.Solicitudes.Add(solicitud);
            await context.SaveChangesAsync();

            var servicio = new SolicitudService(context);

            var resultado = await servicio.EliminarAsync(solicitud.Id);

            var registro = await context.Solicitudes
                .FirstOrDefaultAsync(s => s.Id == solicitud.Id);

            Assert.True(resultado);
            Assert.Null(registro);
        }

        [Fact]
        public async Task EliminarAsync_DebeDevolverFalseCuandoNoExiste()
        {
            using var context = CrearContexto();
            var servicio = new SolicitudService(context);

            var resultado = await servicio.EliminarAsync(999);

            Assert.False(resultado);
        }
    }
}
