using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class CanalizacionRepository : ICanalizacionRepository
{
    private readonly SidiDbContext _db;
    public CanalizacionRepository(SidiDbContext db) => _db = db;

    public async Task<Canalizacion?> GetByFolioAsync(string folio, CancellationToken ct = default)
        => await _db.Canalizaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Timeline.OrderBy(t => t.Fecha))
            .FirstOrDefaultAsync(c => c.Folio == folio, ct);

    public async Task<List<Canalizacion>> BuscarAsync(string? grado, string? grupo, string? estado, CancellationToken ct = default)
    {
        var query = _db.Canalizaciones
            .Include(c => c.Estudiante)
            .Include(c => c.Timeline)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(c => c.Estado == estado);

        if (!string.IsNullOrWhiteSpace(grado))
            query = query.Where(c => c.Estudiante.Grado == grado);

        if (!string.IsNullOrWhiteSpace(grupo))
            query = query.Where(c => c.Estudiante.Grupo == grupo);

        return await query.OrderByDescending(c => c.FechaCreacion).AsNoTracking().ToListAsync(ct);
    }

    public async Task<List<Canalizacion>> GetByEstudianteAsync(string curp, CancellationToken ct = default)
        => await _db.Canalizaciones
            .Include(c => c.Timeline)
            .Where(c => c.EstudianteCurp == curp)
            .OrderByDescending(c => c.FechaCreacion)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task AddAsync(Canalizacion c, CancellationToken ct = default)
        => await _db.Canalizaciones.AddAsync(c, ct);

    public async Task AddEventoAsync(EventoCanalizacion e, CancellationToken ct = default)
        => await _db.EventosCanalizacion.AddAsync(e, ct);

    public void Update(Canalizacion c) => _db.Canalizaciones.Update(c);

    public async Task<bool> ExisteFolioAsync(string folio, CancellationToken ct = default)
        => await _db.Canalizaciones.AnyAsync(c => c.Folio == folio, ct);

// CanalizacionRepository
public async Task<Canalizacion?> GetByCodigoVerificacionAsync(string codigo, CancellationToken ct = default)
    => await _db.Canalizaciones
        .Include(c => c.Estudiante)
        .FirstOrDefaultAsync(c => c.CodigoVerificacion == codigo, ct);


public async Task<List<Canalizacion>> GetAllAsync(CancellationToken ct = default)
    => await _db.Canalizaciones.AsNoTracking().ToListAsync(ct);

}