using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IIncidenciaRepository
{
    Task<Incidencia?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Incidencia>> BuscarAsync(string? curp, string? estado, string? severidad, CancellationToken ct = default);
    Task<List<Incidencia>> GetByEstudianteAsync(string curp, CancellationToken ct = default);
    Task AddAsync(Incidencia incidencia, CancellationToken ct = default);
    Task<int> CountByFolioPrefixAsync(string prefix, CancellationToken ct = default);
    void Update(Incidencia incidencia);
    void Delete(Incidencia incidencia);
    Task<Acuerdo> AddAcuerdoAsync(Acuerdo acuerdo, CancellationToken ct = default);
    Task<Incidencia?> GetByFolioAsync(string folio, CancellationToken ct = default);
    Task<Incidencia?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default);
}