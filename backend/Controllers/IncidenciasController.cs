using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidieneApi.DTOs;
using SidieneApi.Services;

namespace SidieneApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class IncidenciasController : ControllerBase
    {
        private readonly IIncidentService _incidentService;
        public IncidenciasController(IIncidentService incidentService) => _incidentService = incidentService;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? fecha, [FromQuery] string? nombre, [FromQuery] string? severidad)
        {
            var incidents = await _incidentService.GetAllAsync(fecha, nombre, severidad);
            return Ok(new { success = true, data = incidents, count = incidents.Count() });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var incident = await _incidentService.GetByIdAsync(id);
            if (incident == null) return NotFound(new { success = false, message = "Incidencia no encontrada" });
            return Ok(new { success = true, data = incident });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IncidentCreateDto dto)
        {
            try
            {
                var incident = await _incidentService.CreateAsync(dto);
                return Ok(new { success = true, message = "Incidencia registrada exitosamente", data = incident });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] IncidentUpdateDto dto)
        {
            try
            {
                var incident = await _incidentService.UpdateAsync(id, dto);
                return Ok(new { success = true, message = "Incidencia actualizada", data = incident });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Incidencia no encontrada" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _incidentService.DeleteAsync(id);
                return Ok(new { success = true, message = "Incidencia eliminada" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Incidencia no encontrada" });
            }
        }

        [HttpGet("student/{idEstudiante}")]
        public async Task<IActionResult> GetByStudent(string idEstudiante)
        {
            var incidents = await _incidentService.GetAllAsync(null, null, null);
            var filtered = incidents.Where(i => i.IdEstudiante == idEstudiante);
            return Ok(new { success = true, data = filtered });
        }
    }
}