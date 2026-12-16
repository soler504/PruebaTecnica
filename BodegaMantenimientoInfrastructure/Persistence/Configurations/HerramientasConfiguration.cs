using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class HerramientasConfiguration : IEntityTypeConfiguration<Herramientas>
    {
        public void Configure(EntityTypeBuilder<Herramientas> builder)
        {
            builder.ToTable("herramientas");
            builder.HasKey(t => t.Id);
        }
    }
}
