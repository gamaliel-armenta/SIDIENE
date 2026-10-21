using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/tutor")]
[Authorize(Policy = "GestionEscolar")]
public class TutoresController : ControllerBase
{
    private readonly ITutorService _service;
    private readonly IEstudianteService _estudianteService;
    private readonly IPdfService _pdf;

    public TutoresController(
        ITutorService service,
        IEstudianteService estudianteService,
        IPdfService pdf)
    {
        _service = service;
        _estudianteService = estudianteService;
        _pdf = pdf;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? searchQuery, CancellationToken ct)
    {
        var result = await _service.BuscarAsync(searchQuery, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{curp}")]
    public async Task<IActionResult> GetByCurp(string curp, CancellationToken ct)
    {
        var t = await _service.GetByCurpAsync(curp, ct);
        if (t is null)
            return NotFound(new { success = false, message = "Tutor no encontrado" });
        return Ok(new { success = true, data = t });
    }

    [HttpGet("student/{estudianteCurp}")]
    public async Task<IActionResult> GetByEstudiante(string estudianteCurp, CancellationToken ct)
    {
        var result = await _service.GetByEstudianteAsync(estudianteCurp, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{curp}/students")]
    public async Task<IActionResult> GetEstudiantes(string curp, CancellationToken ct)
    {
        var t = await _service.GetByCurpAsync(curp, ct);
        if (t is null)
            return NotFound(new { success = false, message = "Tutor no encontrado" });
        return Ok(new { success = true, data = t.Estudiantes });
    }

    [HttpGet("parentescos")]
    public async Task<IActionResult> GetParentescos(CancellationToken ct)
    {
        var result = await _service.GetParentescosAsync(ct);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearTutorDto dto, CancellationToken ct)
    {
        try
        {
            var nuevo = await _service.CrearAsync(dto, ct);
            return StatusCode(201, new { success = true, data = nuevo, message = "Tutor registrado" });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPut("{curp}")]
    public async Task<IActionResult> Actualizar(string curp, [FromBody] ActualizarTutorDto dto, CancellationToken ct)
    {
        try
        {
            var actualizado = await _service.ActualizarAsync(curp, dto, ct);
            return Ok(new { success = true, data = actualizado, message = "Tutor actualizado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }
    [HttpGet("pdf")]
    public async Task<IActionResult> ExportarListaPdf(
    [FromQuery] string? searchQuery,
    CancellationToken ct)
    {
        var tutores = await _service.BuscarAsync(searchQuery, ct);

        var lista = new List<TutorPdfDto>();
        foreach (var t in tutores)
        {
            // Cargar estudiantes a cargo
            var estudiantes = new List<EstudiantePdfDto>();
            foreach (var curp in t.Estudiantes)
            {
                var est = await _estudianteService.GetByCurpAsync(curp, ct);
                if (est is not null)
                {
                    estudiantes.Add(new EstudiantePdfDto(
                        Curp: est.Curp,
                        NombreCompleto: $"{est.Nombres} {est.ApellidoPaterno} {est.ApellidoMaterno}".Trim(),
                        Grado: est.Grado,
                        Grupo: est.Grupo,
                        Generacion: "2427",
                        Taller: "Informática"
                    ));
                }
            }

            lista.Add(new TutorPdfDto(
                Curp: t.Curp,
                NombreCompleto: $"{t.Nombres} {t.ApellidoPaterno} {t.ApellidoMaterno}".Trim(),
                Parentesco: t.Parentesco,
                Telefono: t.Telefono,
                Email: t.Email,
                EstudiantesACargo: estudiantes
            ));
        }

        var dto = new TutorListaPdfDto(DateTime.UtcNow, lista);
        var bytes = _pdf.GenerarTutoresPdf(dto);
        return File(bytes, "application/pdf", $"tutores_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }

    [HttpPost("pdf-lista")]
    public async Task<IActionResult> PdfLista(
        [FromBody] PdfListaRequest body,
        CancellationToken ct)
    {
        if (body?.Curps is null || body.Curps.Count == 0)
            return BadRequest(new { success = false, message = "Debes enviar al menos una CURP" });

        var dto = await _service.ObtenerListaParaPdfAsync(body.Curps, ct);
        var pdf = _pdf.GenerarTutoresPdf(dto);

        return File(pdf, "application/pdf",
            $"tutores_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }

    public record PdfListaRequest(List<string> Curps);
}