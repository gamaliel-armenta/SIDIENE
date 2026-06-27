using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidieneApi.DTOs;
using SidieneApi.Services;

namespace SidieneApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IExpedienteService _expedienteService;
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchQuery, [FromQuery] string? grado, [FromQuery] string? grupo)
        {
            var students = await _studentService.GetAllAsync(searchQuery, grado, grupo);
            return Ok(new { success = true, data = students, count = students.Count() });
        }

        [HttpGet("{curp}")]
        public async Task<IActionResult> GetByCurp(string curp)
        {
            var student = await _studentService.GetByCurpAsync(curp);
            if (student == null) return NotFound(new { success = false, message = "Estudiante no encontrado" });
            return Ok(new { success = true, data = student });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentCreateDto dto)
        {
            try
            {
                var student = await _studentService.CreateAsync(dto);
                return Ok(new { success = true, message = "Estudiante registrado exitosamente", data = new { curp = student.Curp } });
            }
            catch (Exception ex)
            {
                // Capturar la inner exception si existe
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(new { success = false, message = innerMessage });
            }
        }

        [HttpPut("{curp}")]
        public async Task<IActionResult> Update(string curp, [FromBody] StudentUpdateDto dto)
        {
            try
            {
                var student = await _studentService.UpdateAsync(curp, dto);
                return Ok(new { success = true, message = "Estudiante actualizado", data = student });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Estudiante no encontrado" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{curp}")]
        public async Task<IActionResult> Delete(string curp)
        {
            try
            {
                await _studentService.DeleteAsync(curp);
                return Ok(new { success = true, message = "Estudiante eliminado" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Estudiante no encontrado" });
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadPdf(IFormFile file)
        {
            try
            {
                var result = await _studentService.UploadPdfAsync(file);
                return Ok(new { success = true, message = "Archivo procesado", data = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("by-grade-group")]
        public async Task<IActionResult> GetByGradeGroup([FromQuery] string grado, [FromQuery] string grupo)
        {
            if (string.IsNullOrEmpty(grado) || string.IsNullOrEmpty(grupo))
                return BadRequest(new { success = false, message = "Grado y grupo son requeridos" });

            var students = await _studentService.GetAllAsync(null, grado, grupo);
            var result = students.Select(s => new { s.Curp, nombre_completo = $"{s.Nombres} {s.ApellidoPaterno} {s.ApellidoMaterno}".Trim() });
            return Ok(new { success = true, data = result });
        }


[HttpGet("with-expediente")]
public async Task<IActionResult> GetStudentsWithExpediente([FromQuery] string grado, [FromQuery] string grupo)
{
    var students = await _expedienteService.GetStudentsWithExpedienteAsync(grado, grupo);
    return Ok(new { success = true, data = students });
}

    }
}