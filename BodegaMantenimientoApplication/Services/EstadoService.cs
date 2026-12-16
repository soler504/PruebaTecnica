using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Messages;
using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Repositories;
using BodegaMantenimientoInfrastructure.Response;
using Microsoft.Extensions.Logging;

namespace BodegaMantenimientoApplication.Services
{
    public class EstadoService(IEstadoRepository estadoRepository,
        ILogger<EstadoService> logger) : IEstadoService
    {
        public async Task<JsonCustomResponse<List<Estados>>> ObtenerEstados()
        {
            try
            {
                var tecnicos = await estadoRepository.ObtenerEstados();
                return JsonCustomResponse<List<Estados>>.Success(tecnicos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, nameof(ObtenerEstados));
                return JsonCustomResponse<List<Estados>>.BadRequest(EstadoMessages.MS001);
            }
        }
    }
}
