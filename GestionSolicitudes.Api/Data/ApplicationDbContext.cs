using GestionSolicitudes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSolicitudes.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Solicitud> Solicitudes { get; set; }
    }
}