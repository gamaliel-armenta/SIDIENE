using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;

namespace SIDIENE.Infrastructure.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly SidiDbContext _db;

    public PasswordResetTokenRepository(SidiDbContext db) => _db = db;

    public async Task<PasswordResetToken?> GetByCurpYCodigoAsync(
        string curp, string codigoHash, CancellationToken ct = default)
        => await _db.PasswordResetTokens
            .Where(t => t.Curp == curp && t.CodigoHash == codigoHash && !t.Usado)
            .OrderByDescending(t => t.CreadoEn)
            .FirstOrDefaultAsync(ct);

    public async Task AddAsync(PasswordResetToken token, CancellationToken ct = default)
        => await _db.PasswordResetTokens.AddAsync(token, ct);

    public void Update(PasswordResetToken token)
        => _db.PasswordResetTokens.Update(token);

    public async Task InvalidarActivosAsync(string curp, CancellationToken ct = default)
    {
        var activos = await _db.PasswordResetTokens
            .Where(t => t.Curp == curp && !t.Usado)
            .ToListAsync(ct);

        foreach (var t in activos)
            t.Usado = true;
    }
}