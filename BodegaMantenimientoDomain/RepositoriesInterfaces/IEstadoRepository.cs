using BodegaMantenimientoDomain.Entities;

namespace BodegaMantenimientoDomain.RepositoriesInterfaces
{
    public interface IEstadoRepository
    {
        Task<List<Estados>> ObtenerEstados();
    }
}
