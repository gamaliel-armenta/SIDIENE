using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class IncidenciaRepository : IIncidenciaRepository
{
    private readonly SidiDbContext _db;
    public IncidenciaRepository(SidiDbContext db) => _db = db;

public async Task<Incidencia?> GetByIdAsync(int id, CancellationToken ct = default)
    => await _db.Incidencias
        .Include(i => i.Motivo)          // ← NUEVO
        .Include(i => i.Acuerdos)
        .FirstOrDefaultAsync(i => i.Id == id, ct);

public async Task<List<Incidencia>> BuscarAsync(string? curp, string? estado, string? severidad, CancellationToken ct = default)
{
    var query = _db.Incidencias
        .Include(i => i.Motivo)          // ← NUEVO
        .Include(i => i.Acuerdos)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(curp))
        query = query.Where(i => i.EstudianteCurp == curp);

    if (!string.IsNullOrWhiteSpace(estado))
        query = query.Where(i => i.Estado == estado);

    if (!string.IsNullOrWhiteSpace(severidad))
        query = query.Where(i => i.NivelSeveridad == severidad);

        return await query.OrderByDescending(i => i.Fecha).AsNoTracking().ToListAsync(ct);
    }

public async Task<List<Incidencia>> GetByEstudianteAsync(string curp, CancellationToken ct = default)
    => await _db.Incidencias
        .Include(i => i.Motivo)      // ← importante
        .Include(i => i.Acuerdos)
        .Where(i => i.EstudianteCurp == curp)
        .OrderByDescending(i => i.Fecha)
        .AsNoTracking()
        .ToListAsync(ct);
    public async Task AddAsync(Incidencia incidencia, CancellationToken ct = default)
        => await _db.Incidencias.AddAsync(incidencia, ct);

    public void Update(Incidencia incidencia) => _db.Incidencias.Update(incidencia);
    public void Delete(Incidencia incidencia) => _db.Incidencias.Remove(incidencia);

    public async Task<Acuerdo> AddAcuerdoAsync(Acuerdo acuerdo, CancellationToken ct = default)
    {
        await _db.Acuerdos.AddAsync(acuerdo, ct);
        return acuerdo;
    }

    public async Task<int> CountByFolioPrefixAsync(string prefix, CancellationToken ct = default)
        => await _db.Incidencias
            .CountAsync(i => i.Folio.StartsWith(prefix), ct);

    public async Task<Incidencia?> GetByFolioAsync(string folio, CancellationToken ct = default)
    => await _db.Incidencias
        .Include(i => i.Motivo)
        .Include(i => i.Acuerdos)
        .FirstOrDefaultAsync(i => i.Folio == folio, ct);

        // IncidenciaRepository
public async Task<Incidencia?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default)
    => await _db.Incidencias
        .Include(i => i.Motivo)
        .Include(i => i.Acuerdos)
        .FirstOrDefaultAsync(i => i.CodigoVerificacion == codigo, ct);

}