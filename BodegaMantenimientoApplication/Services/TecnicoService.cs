using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Messages;
using BodegaMantenimientoDomain.Entities;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Response;
using Microsoft.Extensions.Logging;

namespace BodegaMantenimientoApplication.Services
{
    public class TecnicoService(
        ITecnicoRepository tecnicoRepository,
        ILogger<TecnicoService> logger) : ITecnicoService
    {
        public async Task<JsonCustomResponse<List<Tecnicos>>> ObtenerTecnicos()
        {
            try
            {
                var tecnicos = await tecnicoRepository.ObtenerTecnicos();
                return JsonCustomResponse<List<Tecnicos>>.Success(tecnicos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, nameof(ObtenerTecnicos));
                return JsonCustomResponse<List<Tecnicos>>.BadRequest(TecnicoMessages.MS001);
            }
        }
    }
}
