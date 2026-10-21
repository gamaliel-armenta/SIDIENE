using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly SidiDbContext _db;

    public UnitOfWork(SidiDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}