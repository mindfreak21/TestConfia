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
    public class IncidenciaController : ControllerBase
    {
        private readonly IncidenciaService _service;

        public IncidenciaController(IncidenciaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Incidencia>>> GetAll()
        {
            var incidencias = await _service.GetAllIncidencias();
            return Ok(incidencias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Incidencia>> GetById(int id)
        {
            var incidencia = await _service.GetIncidenciaById(id);
            if (incidencia == null)
            {
                return NotFound();
            }

            return Ok(incidencia);
        }

        [HttpPost]
        public async Task<ActionResult<Incidencia>> Create(Incidencia incidencia)
        {
            var created = await _service.CreateIncidencia(incidencia);
            return CreatedAtAction(nameof(GetById), new { id = created.IncidenciaId.ToString() }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Incidencia incidencia)
        {
            var existing = await _service.GetIncidenciaById(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Allowed status values (case-insensitive)
            var allowedEstados = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Pendiente",
                "En Proceso",
                "En Espera",
                "Resuelto",
                "Cerrado"
            };

            // If Estado was provided, validate it; only then modify Estado.
            if (!string.IsNullOrWhiteSpace(incidencia.Estado))
            {
                var estadoTrimmed = incidencia.Estado.Trim();
                if (!allowedEstados.Contains(estadoTrimmed))
                {
                    return BadRequest(new
                    {
                        error = "Estado inválido.",
                        allowed = allowedEstados
                    });
                }

                existing.Estado = estadoTrimmed;
            }

            // Map other updatable public fields
            existing.Titulo = incidencia.Titulo;
            existing.CategoriaId = incidencia.CategoriaId;
            existing.NivelSeguridadId = incidencia.NivelSeguridadId;
            existing.FechaRegistro = incidencia.FechaRegistro;
            existing.Notas = incidencia.Notas;

            await _service.UpdateIncidencia(existing);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetIncidenciaById(id);
            if (existing == null)
            {
                return NotFound();
            }

            await _service.DeleteIncidencia(existing);

            return NoContent();
        }
    }
}
