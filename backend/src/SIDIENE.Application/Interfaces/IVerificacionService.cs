using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IVerificacionService
{
    Task<VerificacionResultDto?> VerificarAsync(string codigo, CancellationToken ct = default);
}