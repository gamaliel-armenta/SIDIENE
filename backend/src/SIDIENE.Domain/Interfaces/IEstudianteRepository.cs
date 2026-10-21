using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IEstudianteRepository
{
    Task<Estudiante?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<List<Estudiante>> BuscarAsync(string? grado, string? grupo, string? q, CancellationToken ct = default);
    Task AddAsync(Estudiante estudiante, CancellationToken ct = default);
    void Update(Estudiante estudiante);
    void Delete(Estudiante estudiante);
    Task<bool> ExisteAsync(string curp, CancellationToken ct = default);
    // IEstudianteRepository.cs
Task<List<Estudiante>> GetAllAsync(CancellationToken ct = default);
}