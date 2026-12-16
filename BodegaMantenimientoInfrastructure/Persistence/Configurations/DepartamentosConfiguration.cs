using BodegaMantenimientoDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BodegaMantenimientoInfrastructure.Persistence.Configurations
{
    public class DepartamentosConfiguration : IEntityTypeConfiguration<Departamentos>
    {
        public void Configure(EntityTypeBuilder<Departamentos> builder)
        {
            builder.ToTable("departamentos");
            builder.HasKey(t => t.Id);
        }
    }
}
