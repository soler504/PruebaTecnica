using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BodegaMantenimientoInfrastructure.Persistence.Repositories
{
    public class TecnicoRepository(BodegaMantenimientoDbContext context) : ITecnicoRepository
    {
        public async Task<List<Tecnicos>> ObtenerTecnicos()
        {
            return await context.Tecnicos.AsNoTracking().ToListAsync();
        }
    }
}
