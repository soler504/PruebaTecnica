using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class TecnicosConfiguration : IEntityTypeConfiguration<Tecnicos>
    {
        public void Configure(EntityTypeBuilder<Tecnicos> builder)
        {
            builder.ToTable("tecnicos");
            builder.HasKey(t => t.Id);
        }
    }
}
