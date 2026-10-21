using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IEstudianteService
{
    Task<List<EstudianteDto>> BuscarAsync(string? grado, string? grupo, string? q, CancellationToken ct = default);
    Task<EstudianteDto?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto, CancellationToken ct = default);
    Task<EstudianteDto> ActualizarAsync(string curp, ActualizarEstudianteDto dto, CancellationToken ct = default);
    Task<EstudianteDto> CambiarEstadoAsync(string curp, string nuevoEstado, CancellationToken ct = default);
    Task DeleteAsync(string curp, CancellationToken ct = default);
    Task<EstudianteListaPdfDto> ObtenerListaParaPdfAsync(List<string> curps, CancellationToken ct = default);
}