using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidieneApi.DTOs;
using SidieneApi.Services;

namespace SidieneApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TutorsController : ControllerBase
    {
        private readonly ITutorService _tutorService;
        public TutorsController(ITutorService tutorService) => _tutorService = tutorService;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchQuery)
        {
            var tutors = await _tutorService.GetAllAsync(searchQuery);
            return Ok(new { success = true, data = tutors, count = tutors.Count() });
        }

        [HttpGet("{curp}")]
        public async Task<IActionResult> GetByCurp(string curp)
        {
            var tutor = await _tutorService.GetByCurpAsync(curp);
            if (tutor == null) return NotFound(new { success = false, message = "Tutor no encontrado" });
            return Ok(new { success = true, data = tutor });
        }

        [HttpGet("student/{curp}")]
        public async Task<IActionResult> GetByStudentCurp(string curp)
        {
            var tutors = await _tutorService.GetByStudentCurpAsync(curp);
            return Ok(new { success = true, data = tutors, count = tutors.Count() });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TutorCreateDto dto)
        {
            try
            {
                var tutor = await _tutorService.CreateAsync(dto);
                return Ok(new { success = true, message = "Tutor registrado exitosamente", data = new { curp = tutor.Curp } });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Esto te dará el detalle real en la respuesta
                return StatusCode(500, new { success = false, message = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        [HttpPut("{curp}")]
        public async Task<IActionResult> Update(string curp, [FromBody] TutorUpdateDto dto)
        {
            try
            {
                var tutor = await _tutorService.UpdateAsync(curp, dto);
                return Ok(new { success = true, message = "Tutor actualizado", data = tutor });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Tutor no encontrado" });
            }
        }

        [HttpDelete("{curp}")]
        public async Task<IActionResult> Delete(string curp)
        {
            try
            {
                await _tutorService.DeleteAsync(curp);
                return Ok(new { success = true, message = "Tutor eliminado" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Tutor no encontrado" });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportTutorsPDF([FromQuery] string studentCurp)
        {
            // Aquí iría la lógica para generar PDF (con QuestPDF u otra librería)
            // Por ahora retornamos un placeholder
            return Ok(new { success = true, message = "PDF generado (mock)" });
        }
    }
}