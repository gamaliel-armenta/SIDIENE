using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IPasswordRecoveryService
{
    Task SolicitarCodigoAsync(SolicitarRecuperacionDto dto, CancellationToken ct = default);
    Task ConfirmarRecuperacionAsync(ConfirmarRecuperacionDto dto, CancellationToken ct = default);
}