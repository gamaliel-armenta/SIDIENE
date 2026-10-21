using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class ExpedienteRepository : IExpedienteRepository
{
    private readonly SidiDbContext _db;
    public ExpedienteRepository(SidiDbContext db) => _db = db;

    public async Task<Expediente?> GetByFolioAsync(string folio, CancellationToken ct = default)
        => await _db.Expedientes
            .Include(e => e.Estudiante)
            .FirstOrDefaultAsync(e => e.Folio == folio, ct);

    public async Task<Expediente?> GetByEstudianteAsync(string curp, CancellationToken ct = default)
        => await _db.Expedientes
            .Include(e => e.Estudiante)
            .FirstOrDefaultAsync(e => e.EstudianteCurp == curp, ct);

    public async Task<List<Expediente>> BuscarAsync(string? grado, string? grupo, CancellationToken ct = default)
    {
        var query = _db.Expedientes.Include(e => e.Estudiante).AsQueryable();

        if (!string.IsNullOrWhiteSpace(grado))
            query = query.Where(e => e.Estudiante.Grado == grado);

        if (!string.IsNullOrWhiteSpace(grupo))
            query = query.Where(e => e.Estudiante.Grupo == grupo);

        return await query.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(Expediente expediente, CancellationToken ct = default)
        => await _db.Expedientes.AddAsync(expediente, ct);

    public void Delete(Expediente e) => _db.Expedientes.Remove(e);

    public async Task<bool> ExisteEstudianteAsync(string curp, CancellationToken ct = default)
        => await _db.Expedientes.AnyAsync(e => e.EstudianteCurp == curp, ct);

    public async Task<List<Expediente>> GetByFoliosAsync(List<string> folios, CancellationToken ct = default)
    => await _db.Expedientes
        .Include(e => e.Estudiante)
        .Where(e => folios.Contains(e.Folio))
        .AsNoTracking()
        .ToListAsync(ct);

        // ExpedienteRepository
public async Task<Expediente?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default)
    => await _db.Expedientes
        .Include(e => e.Estudiante)
        .FirstOrDefaultAsync(e => e.CodigoVerificacion == codigo, ct);
}