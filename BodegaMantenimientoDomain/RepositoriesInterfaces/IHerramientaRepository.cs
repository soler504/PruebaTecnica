using BodegaMantenimientoDomain.Entities;

namespace BodegaMantenimientoDomain.RepositoriesInterfaces
{
    public interface IHerramientaRepository
    {
        Task<List<Herramientas>> ObtenerHerramientas();
    }
}
