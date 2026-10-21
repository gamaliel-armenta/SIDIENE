using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class TutorRepository : ITutorRepository
{
    private readonly SidiDbContext _db;
    public TutorRepository(SidiDbContext db) => _db = db;

    public async Task<Tutor?> GetByCurpAsync(string curp, CancellationToken ct = default)
        => await _db.Tutores
            .Include(t => t.Parentesco)
            .FirstOrDefaultAsync(t => t.Curp == curp, ct);

    public async Task<List<Tutor>> BuscarAsync(string? q, CancellationToken ct = default)
    {
        var query = _db.Tutores.Include(t => t.Parentesco).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.ToLower();
            query = query.Where(x =>
                x.Nombres.ToLower().Contains(t) ||
                x.ApellidoPaterno.ToLower().Contains(t) ||
                x.Curp.ToLower().Contains(t) ||
                (x.Email != null && x.Email.ToLower().Contains(t)));
        }

        return await query.AsNoTracking().ToListAsync(ct);
    }

    public async Task<List<Tutor>> GetByEstudianteAsync(string estudianteCurp, CancellationToken ct = default)
    {
        var curps = await _db.TutoresEstudiantes
            .Where(te => te.EstudianteCurp == estudianteCurp)
            .Select(te => te.TutorCurp)
            .ToListAsync(ct);

        return await _db.Tutores
            .Include(t => t.Parentesco)
            .Where(t => curps.Contains(t.Curp))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<List<Parentesco>> GetParentescosAsync(CancellationToken ct = default)
        => await _db.Parentescos.OrderBy(p => p.Id).ToListAsync(ct);

    public async Task AddAsync(Tutor tutor, CancellationToken ct = default)
        => await _db.Tutores.AddAsync(tutor, ct);

    public async Task AddRelacionAsync(TutorEstudiante relacion, CancellationToken ct = default)
        => await _db.TutoresEstudiantes.AddAsync(relacion, ct);

    public void Update(Tutor tutor) => _db.Tutores.Update(tutor);
    public void Delete(Tutor tutor) => _db.Tutores.Remove(tutor);

    public async Task<bool> ExisteAsync(string curp, CancellationToken ct = default)
        => await _db.Tutores.AnyAsync(t => t.Curp == curp, ct);

    public async Task<List<string>> GetEstudiantesAsociadosAsync(string tutorCurp, CancellationToken ct = default)
        => await _db.TutoresEstudiantes
            .Where(te => te.TutorCurp == tutorCurp)
            .Select(te => te.EstudianteCurp)
            .ToListAsync(ct);

    public void RemoveRelaciones(string tutorCurp)
    {
        var relaciones = _db.TutoresEstudiantes.Where(te => te.TutorCurp == tutorCurp);
        _db.TutoresEstudiantes.RemoveRange(relaciones);
    }

    public async Task<List<Tutor>> GetAllAsync(CancellationToken ct = default)
    => await _db.Tutores.AsNoTracking().ToListAsync(ct);
}