using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class EstudianteRepository : IEstudianteRepository
{
    private readonly SidiDbContext _db;
    public EstudianteRepository(SidiDbContext db) => _db = db;

    public async Task<Estudiante?> GetByCurpAsync(string curp, CancellationToken ct = default)
        => await _db.Estudiantes.FindAsync(new object[] { curp }, ct);

    public async Task<List<Estudiante>> BuscarAsync(string? grado, string? grupo, string? q, CancellationToken ct = default)
    {
        var query = _db.Estudiantes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(grado))
            query = query.Where(e => e.Grado == grado);

        if (!string.IsNullOrWhiteSpace(grupo))
            query = query.Where(e => e.Grupo == grupo);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.ToLower();
            query = query.Where(e =>
                e.Nombres.ToLower().Contains(t) ||
                e.ApellidoPaterno.ToLower().Contains(t) ||
                e.Curp.ToLower().Contains(t));
        }

        return await query.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(Estudiante e, CancellationToken ct = default)
        => await _db.Estudiantes.AddAsync(e, ct);

    public void Update(Estudiante e) => _db.Estudiantes.Update(e);
    public void Delete(Estudiante e) => _db.Estudiantes.Remove(e);

    public async Task<bool> ExisteAsync(string curp, CancellationToken ct = default)
        => await _db.Estudiantes.AnyAsync(e => e.Curp == curp, ct);

    public async Task<List<Estudiante>> GetAllAsync(CancellationToken ct = default)
        => await _db.Estudiantes.AsNoTracking().ToListAsync(ct);
}