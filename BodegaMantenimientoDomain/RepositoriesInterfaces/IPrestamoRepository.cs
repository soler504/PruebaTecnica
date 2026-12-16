using BodegaMantenimientoDomain.Dtos;

namespace BodegaMantenimientoDomain.RepositoriesInterfaces
{
    public interface IPrestamoRepository
    {
        Task<bool> GuardarPrestamoHerramienta(PrestamoDto prestamo);
    }
}
