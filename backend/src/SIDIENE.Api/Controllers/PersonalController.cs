using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;

namespace SIDIENE.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using SIDIENE.Application.Services;

[ApiController]
[Route("api/personal")]
[Authorize(Policy = "SoloDirectivo")]
public class PersonalController : ControllerBase
{
    private readonly IPersonalService _service;
    private readonly IPdfService _pdfService;
    public PersonalController(IPersonalService service, IPdfService pdfService)
    {
            _service = service;
            _pdfService = pdfService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? rol,
        [FromQuery] string? estado,
        [FromQuery] string? searchQuery,
        CancellationToken ct)
    {
        var result = await _service.BuscarAsync(rol, estado, searchQuery, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{curp}")]
    public async Task<IActionResult> GetByCurp(string curp, CancellationToken ct)
    {
        var p = await _service.GetByCurpAsync(curp, ct);
        if (p is null)
            return NotFound(new { success = false, message = "Personal no encontrado" });
        return Ok(new { success = true, data = p });
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPersonalDto dto, CancellationToken ct)
    {
        try
        {
            var nuevo = await _service.CrearAsync(dto, ct);
            return StatusCode(201, new { success = true, data = nuevo, message = "Personal registrado" });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPut("{curp}")]
    public async Task<IActionResult> Actualizar(string curp, [FromBody] ActualizarPersonalDto dto, CancellationToken ct)
    {
        try
        {
            var actualizado = await _service.ActualizarAsync(curp, dto, ct);
            return Ok(new { success = true, data = actualizado, message = "Personal actualizado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPatch("{curp}/estado")]
    public async Task<IActionResult> CambiarEstado(string curp, [FromBody] CambiarEstadoPersonalDto dto, CancellationToken ct)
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
    public async Task<IActionResult> Delete(string curp, CancellationToken ct)
    {
        try
        {
            await _service.DeleteAsync(curp, ct);
            return Ok(new { success = true, message = "Personal eliminado" });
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
    var pdf = _pdfService.GenerarListaPersonalPdf(dto);

    return File(pdf, "application/pdf",
        $"personal_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
}

public record PdfListaRequest(List<string> Curps);
}