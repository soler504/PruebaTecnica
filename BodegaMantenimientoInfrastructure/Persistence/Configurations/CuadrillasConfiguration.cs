using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class CuadrillasConfiguration : IEntityTypeConfiguration<Cuadrillas>
    {
        public void Configure(EntityTypeBuilder<Cuadrillas> builder)
        {
            builder.ToTable("cuadrillas");
            builder.HasKey(t => t.Id);
        }
    }
}
