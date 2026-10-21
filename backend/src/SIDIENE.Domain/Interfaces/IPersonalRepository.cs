using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IPersonalRepository
{
    Task<Personal?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<Personal?> GetByCorreoAsync(string correo, CancellationToken ct = default);
    Task<List<Personal>> BuscarAsync(string? rol, string? estado, string? q, CancellationToken ct = default);
    Task AddAsync(Personal personal, CancellationToken ct = default);
    void Update(Personal personal);
    void Delete(Personal personal);
    Task<bool> ExisteCurpAsync(string curp, CancellationToken ct = default);
    Task<bool> ExisteCorreoAsync(string correo, CancellationToken ct = default);
    Task<List<Personal>> GetAllAsync(CancellationToken ct = default);
}