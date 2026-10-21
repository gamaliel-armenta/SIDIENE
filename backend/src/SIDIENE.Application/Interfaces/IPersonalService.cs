using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IPersonalService
{
    Task<List<PersonalDto>> BuscarAsync(string? rol, string? estado, string? q, CancellationToken ct = default);
    Task<PersonalDto?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<PersonalDto> CrearAsync(CrearPersonalDto dto, CancellationToken ct = default);
    Task<PersonalDto> ActualizarAsync(string curp, ActualizarPersonalDto dto, CancellationToken ct = default);
    Task<PersonalDto> CambiarEstadoAsync(string curp, string nuevoEstado, CancellationToken ct = default);
    Task DeleteAsync(string curp, CancellationToken ct = default);
    Task<PersonalListaPdfDto> ObtenerListaParaPdfAsync(List<string> curps, CancellationToken ct = default);
}