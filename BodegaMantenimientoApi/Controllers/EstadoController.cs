using BodegaMantenimientoApplication.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace BodegaMantenimientoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadoController(IEstadoService estadoService) : ControllerBase
    {
        [HttpGet, Route("ObtenerEstados")]
        public async Task<IActionResult> ObtenerEstados()
        {
            var response = await estadoService.ObtenerEstados();
            return response.IsOk ? Ok(response) : BadRequest(response);
        }
    }
}
