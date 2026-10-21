using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IIncidenciaService
{
    Task<IncidenciaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<IncidenciaDto>> BuscarAsync(string? curp, string? estado, string? severidad, CancellationToken ct = default);
    Task<List<IncidenciaDto>> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default);
    Task<IncidenciaDto> ValidarAsync(int id, CancellationToken ct = default);
    Task<AcuerdoDto> AgregarAcuerdoAsync(int incidenciaId, CrearAcuerdoDto dto, CancellationToken ct = default);
    Task<IncidenciaDto?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<IncidenciaListaPdfDto> ObtenerListaParaPdfAsync(List<string> folios, CancellationToken ct = default);
}