using BodegaMantenimientoApp.Messages;
using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Shared;
using Newtonsoft.Json;

namespace BodegaMantenimientoApp.Services
{
    public class HerramientaService
    {
        public static async Task<JsonCustomResponse<List<Herramientas>>> ObtenerHerramientas()
        {
            try
            {
                var request = RequestService.GetHttpRequestMessage(RouteEndpoints.ObtenerHerramientasEndpoint);

                string? jsonresponse = await RequestService.MakeRequest(request);

                if (string.IsNullOrEmpty(jsonresponse))
                {
                    return JsonCustomResponse<List<Herramientas>>.BadRequest(HerramientaMessages.MS001);
                }

                var result = JsonConvert.DeserializeObject<JsonCustomResponse<List<Herramientas>>>(jsonresponse);
                if (result is null)
                {
                    return JsonCustomResponse<List<Herramientas>>.BadRequest(HerramientaMessages.MS001);
                }

                if (!result.IsOk)
                {
                    return JsonCustomResponse<List<Herramientas>>.BadRequest(result.Message);
                }

                return JsonCustomResponse<List<Herramientas>>.Success(result.Data);
            }
            catch (Exception)
            {
                return JsonCustomResponse<List<Herramientas>>.BadRequest(HerramientaMessages.MS001);
            }
        }
    }
}
