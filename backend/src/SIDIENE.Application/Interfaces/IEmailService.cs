using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IEmailService
{
    Task EnviarAsync(EmailMessageDto mensaje, CancellationToken ct = default);
    Task NotificarIncidenciaAsync(IncidenciaEmailDto dto, CancellationToken ct = default);
    Task NotificarRecuperacionPasswordAsync(RecuperacionPasswordEmailDto dto, CancellationToken ct = default);
}