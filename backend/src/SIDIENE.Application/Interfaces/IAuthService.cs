using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task CambiarPasswordAsync(string curp, CambiarPasswordDto dto, CancellationToken ct = default);
}