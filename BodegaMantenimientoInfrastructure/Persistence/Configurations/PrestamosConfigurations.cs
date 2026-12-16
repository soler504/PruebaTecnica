using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class PrestamosConfigurations : IEntityTypeConfiguration<Prestamos>
    {
        public void Configure(EntityTypeBuilder<Prestamos> builder)
        {
            builder.ToTable("prestamos");
            builder.HasKey(t => t.Id);
        }
    }
}
