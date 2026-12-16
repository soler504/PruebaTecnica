using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class CategoriasHerramientasConfiguration : IEntityTypeConfiguration<CategoriasHerramientas>
    {
        public void Configure(EntityTypeBuilder<CategoriasHerramientas> builder)
        {
            builder.ToTable("categoriasHerramientas");
            builder.HasKey(t => t.Id);
        }
    }
}
