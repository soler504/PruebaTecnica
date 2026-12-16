using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BodegaMantenimientoInfrastructure.Persistence.Repositories
{
    public class HerramientaRepository(BodegaMantenimientoDbContext context) : IHerramientaRepository
    {
        public async Task<List<Herramientas>> ObtenerHerramientas()
        {
            return await context.Herramientas.AsNoTracking().ToListAsync();
        }
    }
}
