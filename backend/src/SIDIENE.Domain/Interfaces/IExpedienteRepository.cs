using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IExpedienteRepository
{
    Task<Expediente?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<Expediente?> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task<List<Expediente>> BuscarAsync(string? grado, string? grupo, CancellationToken ct = default);
    Task AddAsync(Expediente expediente, CancellationToken ct = default);
    void Delete(Expediente expediente);
    Task<bool> ExisteEstudianteAsync(string curp, CancellationToken ct = default);
    Task<List<Expediente>> GetByFoliosAsync(List<string> folios, CancellationToken ct = default);
    Task<Expediente?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default);
}