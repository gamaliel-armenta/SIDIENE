using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface ITutorService
{
    Task<List<TutorDto>> BuscarAsync(string? q, CancellationToken ct = default);
    Task<TutorDto?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<List<TutorDto>> GetByEstudianteAsync(string estudianteCurp, CancellationToken ct = default);
    Task<List<ParentescoDto>> GetParentescosAsync(CancellationToken ct = default);
    Task<TutorDto> CrearAsync(CrearTutorDto dto, CancellationToken ct = default);
    Task<TutorDto> ActualizarAsync(string curp, ActualizarTutorDto dto, CancellationToken ct = default);
    Task<TutorListaPdfDto> ObtenerListaParaPdfAsync(List<string> curps, CancellationToken ct = default);

}

public record ParentescoDto(int Id, string Tipo);