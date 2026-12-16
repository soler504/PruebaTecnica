using BodegaMantenimientoApp.Messages;
using BodegaMantenimientoApp.Models;
using BodegaMantenimientoApp.Shared;
using Newtonsoft.Json;

namespace BodegaMantenimientoApp.Services
{
    public class EstadoService
    {
        public static async Task<JsonCustomResponse<List<Estados>>> ObtenerEstados()
        {
            try
            {
                var request = RequestService.GetHttpRequestMessage(RouteEndpoints.ObtenerEstadosEndpoint);

                string? jsonresponse = await RequestService.MakeRequest(request);

                if (string.IsNullOrEmpty(jsonresponse))
                {
                    return JsonCustomResponse<List<Estados>>.BadRequest(EstadoMessages.MS001);
                }

                var result = JsonConvert.DeserializeObject<JsonCustomResponse<List<Estados>>>(jsonresponse);
                if (result is null)
                {
                    return JsonCustomResponse<List<Estados>>.BadRequest(EstadoMessages.MS001);
                }

                if (!result.IsOk)
                {
                    return JsonCustomResponse<List<Estados>>.BadRequest(result.Message);
                }

                return JsonCustomResponse<List<Estados>>.Success(result.Data);
            }
            catch (Exception)
            {
                return JsonCustomResponse<List<Estados>>.BadRequest(EstadoMessages.MS001);
            }
        }
    }
}
