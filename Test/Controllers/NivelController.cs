using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Core.Models;
using Test.Core.Services;

namespace Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NivelController : ControllerBase
    {
        private readonly NivelService _nivelService;

        public NivelController(NivelService nivelService)
        {
            _nivelService = nivelService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNivel([FromBody] NivelSeguridad nivelSeguridad)
        {
            try
            {
                var createdNivel = await _nivelService.CreateNivel(nivelSeguridad);

                return StatusCode(201, createdNivel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Error al crear el nivel de seguridad", Detail = ex.Message });
            }
        }
    }
}
