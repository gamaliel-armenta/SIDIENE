using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidieneApi.DTOs;
using SidieneApi.Services;

namespace SidieneApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ExpedientesController : ControllerBase
    {
        private readonly IExpedienteService _expedienteService;
        private readonly IPdfService _pdfService;
        public ExpedientesController(IExpedienteService expedienteService, IPdfService pdfService)
        {
            _expedienteService = expedienteService;
            _pdfService = pdfService;
        }
        [HttpGet("student/{idEstudiante}")]
        public async Task<IActionResult> GetByStudent(string idEstudiante)
        {
            var expediente = await _expedienteService.GetByStudentCurpAsync(idEstudiante);
            if (expediente == null) return NotFound(new { success = false, message = "No se encontró expediente para este estudiante" });
            return Ok(new { success = true, data = expediente });
        }

        [HttpPost("incidencia/{idIncidencia}/acuerdos")]
        public async Task<IActionResult> AddAcuerdo(int idIncidencia, [FromBody] AddAcuerdoDto dto)
        {
            try
            {
                await _expedienteService.AddAcuerdoToIncidenciaAsync(idIncidencia, dto);
                return Ok(new { success = true, message = "Acuerdo agregado" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Incidencia no encontrada" });
            }
        }

        [HttpGet("students-with-expediente")]
        public async Task<IActionResult> GetStudentsWithExpediente([FromQuery] string grado, [FromQuery] string grupo)
        {
            if (string.IsNullOrEmpty(grado) || string.IsNullOrEmpty(grupo))
                return BadRequest(new { success = false, message = "Grado y grupo son requeridos" });

            var students = await _expedienteService.GetStudentsWithExpedienteAsync(grado, grupo);
            return Ok(new { success = true, data = students });
        }

        [HttpGet("export/{studentCurp}")]
        public async Task<IActionResult> ExportExpedientePDF(string studentCurp)
        {
            var expediente = await _expedienteService.GetByStudentCurpAsync(studentCurp);
            if (expediente == null)
                return NotFound(new { success = false, message = "Expediente no encontrado" });

            var pdfBytes = _pdfService.GenerateExpedientePDF(expediente);
            return File(pdfBytes, "application/pdf", $"expediente_{studentCurp}.pdf");
        }



    }
}