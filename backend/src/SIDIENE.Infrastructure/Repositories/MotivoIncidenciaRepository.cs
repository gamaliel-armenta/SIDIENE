using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class MotivoIncidenciaRepository : IMotivoIncidenciaRepository
{
    private readonly SidiDbContext _db;
    public MotivoIncidenciaRepository(SidiDbContext db) => _db = db;

    public async Task<MotivoIncidencia?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.MotivosIncidencia.FindAsync(new object[] { id }, ct);

    public async Task<List<MotivoIncidencia>> GetAllActivosAsync(CancellationToken ct = default)
        => await _db.MotivosIncidencia
            .Where(m => m.Activo)
            .OrderBy(m => m.Orden)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<List<MotivoIncidencia>> BuscarAsync(string? nivelSeveridad, string? categoria, CancellationToken ct = default)
    {
        var query = _db.MotivosIncidencia.Where(m => m.Activo).AsQueryable();

        if (!string.IsNullOrWhiteSpace(nivelSeveridad))
            query = query.Where(m => m.NivelSeveridad == nivelSeveridad);

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(m => m.Categoria == categoria);

        return await query.OrderBy(m => m.Orden).AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(MotivoIncidencia m, CancellationToken ct = default)
        => await _db.MotivosIncidencia.AddAsync(m, ct);

    public void Update(MotivoIncidencia m) => _db.MotivosIncidencia.Update(m);

    public async Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct = default)
        => await _db.MotivosIncidencia.AnyAsync(m => m.Codigo == codigo, ct);
    }   