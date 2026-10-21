using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IExpedienteService
{
    Task<ExpedienteDetalleDto?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<ExpedienteDetalleDto?> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task<List<ExpedienteDto>> BuscarAsync(string? grado, string? grupo, CancellationToken ct = default);
    Task<ExpedienteListaPdfDto> ObtenerListaParaPdfAsync(List<string> folios, CancellationToken ct = default);
    Task<ExpedientePdfDto?> ObtenerExpedientePdfAsync(string curp, CancellationToken ct = default);
    Task<ExpedientePdfDto?> ObtenerExpedientePdfPorFolioAsync(string folio, CancellationToken ct = default);
}