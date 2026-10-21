using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/incidencias")]
[Authorize(Policy = "PersonalDocente")]
public class IncidenciasController : ControllerBase
{
    private readonly IIncidenciaService _service;
    private readonly IEstudianteService _estudianteService;
    private readonly IPdfService _pdf;

    public IncidenciasController(
        IIncidenciaService service,
        IEstudianteService estudianteService,
        IPdfService pdf)
    {
        _service = service;
        _estudianteService = estudianteService;
        _pdf = pdf;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? curp,
        [FromQuery] string? estado,
        [FromQuery] string? severidad,
        CancellationToken ct)
    {
        var result = await _service.BuscarAsync(curp, estado, severidad, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var inc = await _service.GetByIdAsync(id, ct);
        if (inc is null)
            return NotFound(new { success = false, message = "Incidencia no encontrada" });
        return Ok(new { success = true, data = inc });
    }

    [HttpGet("catalogos")]
    [Authorize(Policy = "PersonalDocente")]
    public async Task<IActionResult> GetCatalogos(
        [FromServices] IMotivoIncidenciaRepository motivoRepo,
        CancellationToken ct)
    {
        var motivos = await motivoRepo.GetAllActivosAsync(ct);

        return Ok(new
        {
            success = true,
            data = motivos.Select(m => new
            {
                m.Id,
                m.Codigo,
                m.Descripcion,
                m.Categoria,
                m.NivelSeveridad
            })
        });
    }

    [HttpGet("student/{curp}")]
    public async Task<IActionResult> GetByEstudiante(string curp, CancellationToken ct)
    {
        var result = await _service.GetByEstudianteAsync(curp, ct);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearIncidenciaDto dto, CancellationToken ct)
    {
        try
        {
            var nueva = await _service.CrearAsync(dto, ct);
            return StatusCode(201, new { success = true, data = nueva, message = "Incidencia creada" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/validar")]
    public async Task<IActionResult> Validar(int id, CancellationToken ct)
    {
        try
        {
            var result = await _service.ValidarAsync(id, ct);
            return Ok(new { success = true, data = result, message = "Incidencia validada" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("{id:int}/acuerdos")]
    public async Task<IActionResult> AgregarAcuerdo(int id, [FromBody] CrearAcuerdoDto dto, CancellationToken ct)
    {
        try
        {
            var acuerdo = await _service.AgregarAcuerdoAsync(id, dto, ct);
            return StatusCode(201, new { success = true, data = acuerdo, message = "Acuerdo creado" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
    }

    [HttpGet("folio/{folio}")]
    public async Task<IActionResult> GetByFolio(string folio, CancellationToken ct)
    {
        var inc = await _service.GetByFolioAsync(folio, ct);
        if (inc is null)
            return NotFound(new { success = false, message = "Incidencia no encontrada" });
        return Ok(new { success = true, data = inc });
    }

    [HttpGet("folio/{folio}/pdf")]
    public async Task<IActionResult> ExportarPdfPorFolio(string folio, CancellationToken ct)
    {
        var inc = await _service.GetByFolioAsync(folio, ct);
        if (inc is null)
            return NotFound(new { success = false, message = "Incidencia no encontrada" });

        var estudiante = await _estudianteService.GetByCurpAsync(inc.EstudianteCurp, ct);
        if (estudiante is null)
            return NotFound(new { success = false, message = "Estudiante no encontrado" });

        var dto = new IncidenciaIndividualPdfDto(
            Id: inc.Id,
            Folio: inc.Folio,
            FolioExpediente: inc.FolioExpediente ?? "N/A",
            CodigoVerificacion: inc.CodigoVerificacion,
            Estudiante: new EstudiantePdfDto(
                Curp: estudiante.Curp,
                NombreCompleto: $"{estudiante.Nombres} {estudiante.ApellidoPaterno} {estudiante.ApellidoMaterno}".Trim(),
                Grado: estudiante.Grado,
                Grupo: estudiante.Grupo,
                Generacion: $"{estudiante.AnioInicio}-{estudiante.AnioFin}",
                Taller: estudiante.Tecnologia
            ),
            Motivo: inc.MotivoDescripcion,
            Descripcion: inc.Descripcion,
            NivelSeveridad: inc.NivelSeveridad,
            Estado: inc.Estado,
            Fecha: inc.Fecha,
            PersonalRegistro: inc.PersonalRegistro,
            Acuerdos: inc.Acuerdos.Select(a =>
                new AcuerdoPdfDto(a.Id, a.Descripcion, a.Estatus, a.FechaCreacion)).ToList()
        );

        var bytes = _pdf.GenerarIncidenciaPdf(dto);
        return File(bytes, "application/pdf", $"incidencia_{folio}_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }

    [HttpPost("pdf-lista")]
public async Task<IActionResult> PdfLista(
    [FromBody] PdfListaRequest body,
    CancellationToken ct)
{
    if (body?.Folios is null || body.Folios.Count == 0)
        return BadRequest(new { success = false, message = "Debes enviar al menos un folio" });

    var dto = await _service.ObtenerListaParaPdfAsync(body.Folios, ct);
    var pdf = _pdf.GenerarListaIncidenciasPdf(dto);

    return File(pdf, "application/pdf",
        $"incidencias_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
}

public record PdfListaRequest(List<string> Folios);

}



