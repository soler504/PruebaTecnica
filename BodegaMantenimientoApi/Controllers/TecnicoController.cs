using BodegaMantenimientoApplication.InterfacesServices;
using Microsoft.AspNetCore.Mvc;

namespace BodegaMantenimientoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TecnicoController(ITecnicoService tecnicoService) : ControllerBase
    {
        [HttpGet, Route("ObtenerTecnicos")]
        public async Task<IActionResult> ObtenerTecnicos()
        {
            var response = await tecnicoService.ObtenerTecnicos();
            return response.IsOk ? Ok(response) : BadRequest(response);
        }
    }
}
