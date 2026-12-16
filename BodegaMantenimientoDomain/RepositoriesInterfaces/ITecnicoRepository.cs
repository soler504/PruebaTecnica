using BodegaMantenimientoDomain.Entities;

namespace BodegaMantenimientoDomain.RepositoriesInterfaces
{
    public interface ITecnicoRepository
    {
        Task<List<Tecnicos>> ObtenerTecnicos();
    }
}
