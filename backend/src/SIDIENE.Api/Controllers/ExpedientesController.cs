using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/expedientes")]
[Authorize(Policy = "AccesoExpedientes")]
public class ExpedientesController : ControllerBase
{
    private readonly IExpedienteService _service;
    private readonly IPdfService _pdfService;

    public ExpedientesController(IExpedienteService service, IPdfService pdfService)
    {
        _service = service;
        _pdfService = pdfService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? grado,
        [FromQuery] string? grupo,
        CancellationToken ct)
    {
        var result = await _service.BuscarAsync(grado, grupo, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{folio}")]
    public async Task<IActionResult> GetByFolio(string folio, CancellationToken ct)
    {
        var exp = await _service.GetByFolioAsync(folio, ct);
        if (exp is null)
            return NotFound(new { success = false, message = "Expediente no encontrado" });
        return Ok(new { success = true, data = exp });
    }

    [HttpGet("student/{curp}")]
    public async Task<IActionResult> GetByEstudiante(string curp, CancellationToken ct)
    {
        var exp = await _service.GetByEstudianteAsync(curp, ct);
        if (exp is null)
            return NotFound(new { success = false, message = "Expediente no encontrado para ese estudiante" });
        return Ok(new { success = true, data = exp });
    }

    // ============================================================
    // PDF DEL LISTADO DE EXPEDIENTES
    // ============================================================
    [HttpPost("pdf-lista")]
    public async Task<IActionResult> PdfLista(
        [FromBody] PdfListaRequest body,
        CancellationToken ct)
    {
        if (body?.Folios is null || body.Folios.Count == 0)
            return BadRequest(new { success = false, message = "Debes enviar al menos un folio" });

        var dto = await _service.ObtenerListaParaPdfAsync(body.Folios, ct);
        var pdf = _pdfService.GenerarListaExpedientesPdf(dto);

        return File(pdf, "application/pdf",
            $"expedientes_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }


    [HttpGet("{folio}/pdf")]
    public async Task<IActionResult> GetExpedientePdf(string folio, CancellationToken ct)
    {
        var dto = await _service.ObtenerExpedientePdfPorFolioAsync(folio, ct);
        if (dto is null)
            return NotFound(new { success = false, message = "Expediente no encontrado" });

        var pdf = _pdfService.GenerarExpedientePdf(dto);
        return File(pdf, "application/pdf",
            $"expediente_{folio}_{DateTime.Now:yyyyMMdd}.pdf");
    }





    public record PdfListaRequest(List<string> Folios);
}