using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoInfrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BodegaMantenimientoInfrastructure.Persistence.Context
{
    public class BodegaMantenimientoDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<CategoriasHerramientas> CategoriasHerramientas { get; set; }
        public DbSet<Cuadrillas> Cuadrillas { get; set; }
        public DbSet<Departamentos> Departamentos { get; set; }
        public DbSet<Estados> Estados { get; set; }
        public DbSet<Herramientas> Herramientas { get; set; }
        public DbSet<Prestamos> Prestamos { get; set; }
        public DbSet<Tecnicos> Tecnicos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CategoriasHerramientasConfiguration());
            modelBuilder.ApplyConfiguration(new CuadrillasConfiguration());
            modelBuilder.ApplyConfiguration(new DepartamentosConfiguration());
            modelBuilder.ApplyConfiguration(new EstadosConfiguration());
            modelBuilder.ApplyConfiguration(new HerramientasConfiguration());
            modelBuilder.ApplyConfiguration(new PrestamosConfigurations());
            modelBuilder.ApplyConfiguration(new TecnicosConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
