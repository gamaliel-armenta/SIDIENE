using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task<PasswordResetToken?> GetByCurpYCodigoAsync(string curp, string codigoHash, CancellationToken ct = default);
    Task AddAsync(PasswordResetToken token, CancellationToken ct = default);
    void Update(PasswordResetToken token);
    Task InvalidarActivosAsync(string curp, CancellationToken ct = default);
}