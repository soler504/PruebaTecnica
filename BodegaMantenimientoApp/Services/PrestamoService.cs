using BodegaMantenimientoApp.Messages;
using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Shared;
using Newtonsoft.Json;

namespace BodegaMantenimientoApp.Services
{
    public class PrestamoService
    {
        public static async Task<JsonCustomResponse<bool>> GuardarPrestamoHerramienta(Prestamo prestamo)
        {
            try
            {
                string body = JsonConvert.SerializeObject(prestamo);

                var request = RequestService.GetHttpRequestMessage2
                    (RouteEndpoints.GuardarPrestamoHerramientaEndpoint, body);

                string? jsonresponse = await RequestService.MakeRequest(request);

                if (string.IsNullOrEmpty(jsonresponse))
                {
                    return JsonCustomResponse<bool>.BadRequest(PrestamoMessages.MS001);
                }

                var result = JsonConvert.DeserializeObject<JsonCustomResponse<bool>>(jsonresponse);
                if (result is null)
                {
                    return JsonCustomResponse<bool>.BadRequest(PrestamoMessages.MS001);
                }

                if (!result.IsOk)
                {
                    return JsonCustomResponse<bool>.BadRequest(result.Message);
                }

                return JsonCustomResponse<bool>.Success(result.Data);
            }
            catch (Exception)
            {
                return JsonCustomResponse<bool>.BadRequest(PrestamoMessages.MS001);
            }
        }
    }
}
