using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Messages;
using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Persistence.Repositories;
using BodegaMantenimientoInfrastructure.Response;
using Microsoft.Extensions.Logging;

namespace BodegaMantenimientoApplication.Services
{
    public class HerramientaService(
        IHerramientaRepository herramientaRepository,
        ILogger<HerramientaService> logger) : IHerramientaService
    {
        public async Task<JsonCustomResponse<List<Herramientas>>> ObtenerHerramientas()
        {
            try
            {
                var tecnicos = await herramientaRepository.ObtenerHerramientas();
                return JsonCustomResponse<List<Herramientas>>.Success(tecnicos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, nameof(ObtenerHerramientas));
                return JsonCustomResponse<List<Herramientas>>.BadRequest(HerramientaMessages.MS001);
            }
        }
    }
}
