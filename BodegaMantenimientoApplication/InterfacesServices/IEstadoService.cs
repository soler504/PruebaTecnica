using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoInfrastructure.Response;

namespace BodegaMantenimientoApplication.InterfacesServices
{
    public interface IEstadoService
    {
        Task<JsonCustomResponse<List<Estados>>> ObtenerEstados();
    }
}
