using BodegaMantenimientoDomain.Dtos;
using BodegaMantenimientoInfrastructure.Response;

namespace BodegaMantenimientoApplication.InterfacesServices
{
    public interface IPrestamoService
    {
        Task<JsonCustomResponse<bool>> GuardarPrestamoHerramienta(PrestamoDto prestamo);
    }
}
