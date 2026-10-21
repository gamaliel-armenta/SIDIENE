using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface ICanalizacionRepository
{
    Task<Canalizacion?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<List<Canalizacion>> BuscarAsync(string? grado, string? grupo, string? estado, CancellationToken ct = default);
    Task<List<Canalizacion>> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task AddAsync(Canalizacion canalizacion, CancellationToken ct = default);
    Task AddEventoAsync(EventoCanalizacion evento, CancellationToken ct = default);
    void Update(Canalizacion canalizacion);
    Task<bool> ExisteFolioAsync(string folio, CancellationToken ct = default);
    Task<Canalizacion?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default);
}