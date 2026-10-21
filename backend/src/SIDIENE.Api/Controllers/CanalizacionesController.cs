using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIDIENE.Api.Extensions;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/canalizaciones")]
[Authorize(Policy = "VerCanalizaciones")]   // por defecto: TS + PREFECTO + DIRECTIVO
public class CanalizacionesController : ControllerBase
{
    private readonly ICanalizacionService _service;
    private readonly IEstudianteService _estudianteService;
    private readonly IPdfService _pdf;

    public CanalizacionesController(
        ICanalizacionService service,
        IEstudianteService estudianteService,
        IPdfService pdf)
    {
        _service = service;
        _estudianteService = estudianteService;
        _pdf = pdf;
    }

    // ============================================================
    // LECTURA — Prefecto, TS y Directivo
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? grado,
        [FromQuery] string? grupo,
        [FromQuery] string? estado,
        CancellationToken ct)
    {
        var result = await _service.BuscarAsync(grado, grupo, estado, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{folio}")]
    public async Task<IActionResult> GetByFolio(string folio, CancellationToken ct)
    {
        var c = await _service.GetByFolioAsync(folio, ct);
        if (c is null)
            return NotFound(new { success = false, message = "Canalización no encontrada" });
        return Ok(new { success = true, data = c });
    }

    [HttpGet("student/{curp}")]
    public async Task<IActionResult> GetByEstudiante(string curp, CancellationToken ct)
    {
        var result = await _service.GetByEstudianteAsync(curp, ct);
        return Ok(new { success = true, data = result });
    }

    // ============================================================
    // ESCRITURA — Solo Trabajador Social y Directivo
    // ============================================================

    [HttpPost]
    [Authorize(Policy = "GestionarCanalizaciones")]
    public async Task<IActionResult> Crear([FromBody] CrearCanalizacionDto dto, CancellationToken ct)
    {
        try
        {
            var nueva = await _service.CrearAsync(dto, ct);
            return StatusCode(201, new { success = true, data = nueva, message = "Canalización creada" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    [HttpPatch("{folio}/estado")]
    [Authorize(Policy = "GestionarCanalizaciones")]
    public async Task<IActionResult> AvanzarEstado(
        string folio,
        [FromBody] AvanzarEstadoDto dto,
        CancellationToken ct)
    {
        try
        {
            var result = await _service.AvanzarEstadoAsync(folio, dto.NuevoEstado, ct);
            return Ok(new { success = true, data = result, message = "Estado actualizado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("{folio}/eventos")]
    [Authorize(Policy = "GestionarCanalizaciones")]
    public async Task<IActionResult> AgregarEvento(
        string folio,
        [FromBody] AgregarEventoDto dto,
        CancellationToken ct)
    {
        try
        {
            var ev = await _service.AgregarEventoAsync(folio, dto, ct);
            return StatusCode(201, new { success = true, data = ev, message = "Evento agregado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }
    [HttpGet("{folio}/pdf")]
    [Authorize(Policy = "VerCanalizaciones")]
    public async Task<IActionResult> ExportarPdf(string folio, CancellationToken ct)
    {
        var c = await _service.GetByFolioAsync(folio, ct);
        if (c is null)
            return NotFound(new { success = false, message = "Canalización no encontrada" });

        var estudiante = await _estudianteService.GetByCurpAsync(c.EstudianteCurp, ct);
        if (estudiante is null)
            return NotFound(new { success = false, message = "Estudiante no encontrado" });

        var dto = new CanalizacionPdfDto(
            Folio: c.Folio,
            CodigoVerificacion: c.CodigoVerificacion,
            Estudiante: new EstudiantePdfDto(
                Curp: estudiante.Curp,
                NombreCompleto: $"{estudiante.Nombres} {estudiante.ApellidoPaterno} {estudiante.ApellidoMaterno}".Trim(),
                Grado: estudiante.Grado,
                Grupo: estudiante.Grupo,
                Generacion: "2427",
                Taller: "Informátca"
            ),
            Motivo: c.Motivo,
            Departamento: c.Departamento,
            PersonaRecibe: c.PersonaRecibe,
            Estado: c.Estado,
            FechaCreacion: c.FechaCreacion,
            FechaUltimaActualizacion: c.FechaUltimaActualizacion,
            Timeline: c.Timeline.Select(t => new EventoCanalizacionPdfDto(
                t.Id, t.Titulo, t.Descripcion, t.Tipo, t.Fecha)).ToList(),
            Acuerdos: new List<AcuerdoPdfDto>()   // si tenés acuerdos en canalización, mapealos aquí
        );

        var bytes = _pdf.GenerarCanalizacionPdf(dto);
        return File(bytes, "application/pdf", $"canalizacion_{folio}_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }

    [HttpPost("pdf-lista")]
    public async Task<IActionResult> PdfLista(
        [FromBody] PdfListaRequest body,
        CancellationToken ct)
    {
        if (body?.Folios is null || body.Folios.Count == 0)
            return BadRequest(new { success = false, message = "Debes enviar al menos un folio" });

        var dto = await _service.ObtenerListaParaPdfAsync(body.Folios, ct);
        var pdf = _pdf.GenerarListaCanalizacionesPdf(dto);

        return File(pdf, "application/pdf",
            $"canalizaciones_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }

    public record PdfListaRequest(List<string> Folios);

}

public record AvanzarEstadoDto(string NuevoEstado);