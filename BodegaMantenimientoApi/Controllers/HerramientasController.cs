using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoApplication.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BodegaMantenimientoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HerramientasController(IHerramientaService herramientaService) : ControllerBase
    {
        [HttpGet, Route("ObtenerHerramientas")]
        public async Task<IActionResult> ObtenerHerramientas()
        {
            var response = await herramientaService.ObtenerHerramientas();
            return response.IsOk ? Ok(response) : BadRequest(response);
        }
    }
}
