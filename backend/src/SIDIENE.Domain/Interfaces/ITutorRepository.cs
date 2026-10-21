using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface ITutorRepository
{
    Task<Tutor?> GetByCurpAsync(string curp, CancellationToken ct = default);
    Task<List<Tutor>> BuscarAsync(string? q, CancellationToken ct = default);
    Task<List<Tutor>> GetByEstudianteAsync(string estudianteCurp, CancellationToken ct = default);
    Task<List<Parentesco>> GetParentescosAsync(CancellationToken ct = default);
    Task AddAsync(Tutor tutor, CancellationToken ct = default);
    Task AddRelacionAsync(TutorEstudiante relacion, CancellationToken ct = default);
    void Update(Tutor tutor);
    void Delete(Tutor tutor);
    Task<bool> ExisteAsync(string curp, CancellationToken ct = default);
    Task<List<string>> GetEstudiantesAsociadosAsync(string tutorCurp, CancellationToken ct = default);
    void RemoveRelaciones(string tutorCurp);
    Task<List<Tutor>> GetAllAsync(CancellationToken ct = default);
}