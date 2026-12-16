using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoInfrastructure.Response;

namespace BodegaMantenimientoApplication.InterfacesServices
{
    public interface IHerramientaService
    {
        Task<JsonCustomResponse<List<Herramientas>>> ObtenerHerramientas();
    }
}
