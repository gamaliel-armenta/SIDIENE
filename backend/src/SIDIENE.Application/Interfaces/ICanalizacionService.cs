using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface ICanalizacionService
{
    Task<CanalizacionDto?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<List<CanalizacionDto>> BuscarAsync(string? grado, string? grupo, string? estado, CancellationToken ct = default);
    Task<List<CanalizacionDto>> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task<CanalizacionDto> CrearAsync(CrearCanalizacionDto dto, CancellationToken ct = default);
    Task<CanalizacionDto> AvanzarEstadoAsync(string folio, string nuevoEstado, CancellationToken ct = default);
    Task<EventoCanalizacionDto> AgregarEventoAsync(string folio, AgregarEventoDto dto, CancellationToken ct = default);
    Task<CanalizacionListaPdfDto> ObtenerListaParaPdfAsync(List<string> folios, CancellationToken ct = default);
}