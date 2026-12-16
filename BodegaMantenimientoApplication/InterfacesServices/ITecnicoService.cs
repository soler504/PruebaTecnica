using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoInfrastructure.Response;

namespace BodegaMantenimientoApplication.InterfacesServices
{
    public interface ITecnicoService
    {
        Task<JsonCustomResponse<List<Tecnicos>>> ObtenerTecnicos();
    }
}
