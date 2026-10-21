using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class PersonalRepository : IPersonalRepository
{
    private readonly SidiDbContext _db;
    public PersonalRepository(SidiDbContext db) => _db = db;

    public async Task<Personal?> GetByCurpAsync(string curp, CancellationToken ct = default)
        => await _db.Personal.FindAsync(new object[] { curp }, ct);

    public async Task<Personal?> GetByCorreoAsync(string correo, CancellationToken ct = default)
        => await _db.Personal
            .FirstOrDefaultAsync(p => p.Correo == correo.ToLowerInvariant(), ct);

    public async Task<List<Personal>> BuscarAsync(string? rol, string? estado, string? q, CancellationToken ct = default)
    {
        var query = _db.Personal.AsQueryable();

        if (!string.IsNullOrWhiteSpace(rol))
            query = query.Where(p => p.Rol == rol);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Estado == estado);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.ToLower();
            query = query.Where(p =>
                p.Nombres.ToLower().Contains(t) ||
                p.ApellidoPaterno.ToLower().Contains(t) ||
                p.Curp.ToLower().Contains(t) ||
                p.Correo.ToLower().Contains(t));
        }

        return await query.OrderBy(p => p.ApellidoPaterno).ThenBy(p => p.Nombres)
                          .AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(Personal p, CancellationToken ct = default)
        => await _db.Personal.AddAsync(p, ct);

    public void Update(Personal p) => _db.Personal.Update(p);
    public void Delete(Personal p) => _db.Personal.Remove(p);

    public async Task<bool> ExisteCurpAsync(string curp, CancellationToken ct = default)
        => await _db.Personal.AnyAsync(p => p.Curp == curp, ct);

    public async Task<bool> ExisteCorreoAsync(string correo, CancellationToken ct = default)
        => await _db.Personal.AnyAsync(p => p.Correo == correo.ToLowerInvariant(), ct);

        public async Task<List<Personal>> GetAllAsync(CancellationToken ct = default)
    => await _db.Personal.AsNoTracking().ToListAsync(ct);
}