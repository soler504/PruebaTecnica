using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BodegaMantenimientoInfrastructure.Persistence.Repositories
{
    public class EstadoRepository(BodegaMantenimientoDbContext context) : IEstadoRepository
    {
        public async Task<List<Estados>> ObtenerEstados()
        {
            return await context.Estados.AsNoTracking().ToListAsync();
        }
    }
}
