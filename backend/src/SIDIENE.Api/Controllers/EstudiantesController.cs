using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Application.Services;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize(Policy = "GestionEscolar")]
public class EstudiantesController : ControllerBase
{
    private readonly IEstudianteService _service;
    private readonly IPdfService _pdfService;
    public EstudiantesController(IEstudianteService service, IPdfService pdfService){
        _service = service;
        _pdfService = pdfService;
        }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? grado,
        [FromQuery] string? grupo,
        [FromQuery] string? searchQuery,
        CancellationToken ct)
    {
        var result = await _service.BuscarAsync(grado, grupo, searchQuery, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{curp}")]
    public async Task<IActionResult> GetByCurp(string curp, CancellationToken ct)
    {
        var est = await _service.GetByCurpAsync(curp, ct);
        if (est is null)
            return NotFound(new { success = false, message = "Estudiante no encontrado" });
        return Ok(new { success = true, data = est });
    }

    [HttpPost]
    [Authorize(Policy = "SoloDirectivo")]
    public async Task<IActionResult> Crear([FromBody] CrearEstudianteDto dto, CancellationToken ct)
    {
        try
        {
            var nuevo = await _service.CrearAsync(dto, ct);
            return StatusCode(201, new { success = true, data = nuevo, message = "Estudiante registrado" });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPut("{curp}")]
    [Authorize(Policy = "SoloDirectivo")]
    public async Task<IActionResult> Actualizar(
        string curp,
        [FromBody] ActualizarEstudianteDto dto,
        CancellationToken ct)
    {
        try
        {
            var actualizado = await _service.ActualizarAsync(curp, dto, ct);
            return Ok(new { success = true, data = actualizado, message = "Estudiante actualizado" });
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

    [HttpPatch("{curp}/estado")]
    [Authorize(Policy = "SoloDirectivo")]
    public async Task<IActionResult> CambiarEstado(
        string curp,
        [FromBody] CambiarEstadoEstudianteDto dto,
        CancellationToken ct)
    {
        try
        {
            var result = await _service.CambiarEstadoAsync(curp, dto.NuevoEstado, ct);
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

    [HttpDelete("{curp}")]
    [Authorize(Policy = "SoloDirectivo")]
    public async Task<IActionResult> Delete(string curp, CancellationToken ct)
    {
        try
        {
            await _service.DeleteAsync(curp, ct);
            return Ok(new { success = true, message = "Estudiante eliminado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("pdf-lista")]
public async Task<IActionResult> PdfLista(
    [FromBody] PdfListaRequest body,
    CancellationToken ct)
{
    if (body?.Curps is null || body.Curps.Count == 0)
        return BadRequest(new { success = false, message = "Debes enviar al menos una CURP" });

    var dto = await _service.ObtenerListaParaPdfAsync(body.Curps, ct);
    var pdf = _pdfService.GenerarListaEstudiantesPdf(dto);

    return File(pdf, "application/pdf",
        $"estudiantes_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
}

public record PdfListaRequest(List<string> Curps);
}