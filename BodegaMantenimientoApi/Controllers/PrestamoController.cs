using BodegaMantenimientoApplication.InterfacesServices;
using BodegaMantenimientoDomain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BodegaMantenimientoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamoController(IPrestamoService prestamoService) : ControllerBase
    {
        [HttpPost, Route("GuardarPrestamoHerramienta")]
        public async Task<IActionResult> GuardarPrestamoHerramienta([FromBody] PrestamoDto prestamo)
        {
            var response = await prestamoService.GuardarPrestamoHerramienta(prestamo);
            return response.IsOk ? Ok(response) : BadRequest(response);
        }
    }
}
