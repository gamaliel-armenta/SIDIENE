using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IMotivoIncidenciaRepository
{
    Task<MotivoIncidencia?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<MotivoIncidencia>> GetAllActivosAsync(CancellationToken ct = default);
    Task<List<MotivoIncidencia>> BuscarAsync(string? nivelSeveridad, string? categoria, CancellationToken ct = default);
    Task AddAsync(MotivoIncidencia motivo, CancellationToken ct = default);
    void Update(MotivoIncidencia motivo);
    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct = default);
}