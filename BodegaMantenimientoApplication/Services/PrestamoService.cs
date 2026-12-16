using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Messages;
using BodegaMantenimientoDomain.Dtos;
using BodegaMantenimientoDomain.RepositoriesInterfaces;
using BodegaMantenimientoInfrastructure.Response;
using Microsoft.Extensions.Logging;

namespace BodegaMantenimientoApplication.Services
{
    public class PrestamoService(
        IPrestamoRepository prestamoRepository,
        ILogger<PrestamoService> logger) : IPrestamoService
    {
        public async Task<JsonCustomResponse<bool>> GuardarPrestamoHerramienta(PrestamoDto prestamo)
        {
            try
            {
                bool seGuardo = await prestamoRepository.GuardarPrestamoHerramienta(prestamo);
                if (!seGuardo)
                {
                    return JsonCustomResponse<bool>.BadRequest(PrestamoMessages.MS001);
                }

                return JsonCustomResponse<bool>.Success(seGuardo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, nameof(GuardarPrestamoHerramienta));
                return JsonCustomResponse<bool>.BadRequest(PrestamoMessages.MS001);
            }
        }
    }
}
