using Microsoft.EntityFrameworkCore;
using CrmApi.Models;

namespace CrmApi.Data
{
    public class CrmDbContext : DbContext
    {
        public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options) { }

        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Actividad> Actividades { get; set; }
    }
}
