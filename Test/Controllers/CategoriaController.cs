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
    public class CategoriaController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;

        public CategoriaController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoria([FromBody] Categoria categoria)
        {
            try
            {
                var createdCategoria = await _categoriaService.CreateCategoria(categoria);

                return StatusCode(201, createdCategoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Error al crear la categoria", Detail = ex.Message });
            }
        }

    }
}
