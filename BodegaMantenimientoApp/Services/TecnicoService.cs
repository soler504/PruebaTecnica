using BodegaMantenimientoApp.Messages;
using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Shared;
using Newtonsoft.Json;

namespace BodegaMantenimientoApp.Services
{
    public class TecnicoService
    {
        public static async Task<JsonCustomResponse<List<Tecnicos>>> ObtenerTecnicos()
        {
            try
            {
                var request = RequestService.GetHttpRequestMessage(RouteEndpoints.ObtenerTecnicosEndpoint);

                string? jsonresponse = await RequestService.MakeRequest(request);

                if (string.IsNullOrEmpty(jsonresponse))
                {
                    return JsonCustomResponse<List<Tecnicos>>.BadRequest(TecnicoMessages.MS001);
                }

                var result = JsonConvert.DeserializeObject<JsonCustomResponse<List<Tecnicos>>>(jsonresponse);
                if (result is null)
                {
                    return JsonCustomResponse<List<Tecnicos>>.BadRequest(TecnicoMessages.MS001);
                }

                if (!result.IsOk)
                {
                    return JsonCustomResponse<List<Tecnicos>>.BadRequest(result.Message);
                }

                return JsonCustomResponse<List<Tecnicos>>.Success(result.Data);
            }
            catch (Exception)
            {
                return JsonCustomResponse<List<Tecnicos>>.BadRequest(TecnicoMessages.MS001);
            }
        }
    }
}
