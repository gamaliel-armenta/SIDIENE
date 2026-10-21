using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class AuthService : IAuthService
{
    private readonly IPersonalRepository _repo;
    private readonly IJwtService _jwt;
    private readonly IUnitOfWork _uow;

    public AuthService(IPersonalRepository repo, IJwtService jwt, IUnitOfWork uow)
    {
        _repo = repo;
        _jwt = jwt;
        _uow = uow;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var personal = await _repo.GetByCurpAsync(dto.Curp.ToUpperInvariant(), ct)
            ?? throw new UnauthorizedAccessException("Credenciales inválidas");

        if (personal.Estado != "ACTIVO")
            throw new UnauthorizedAccessException("El usuario no está activo");

        if (string.IsNullOrEmpty(personal.PasswordHash) ||
            !BCrypt.Net.BCrypt.Verify(dto.Password, personal.PasswordHash))
            throw new UnauthorizedAccessException("Credenciales inválidas");

        var (token, expira) = _jwt.GenerarToken(personal);

        personal.UltimoLogin = DateTime.UtcNow;
        _repo.Update(personal);
        await _uow.SaveChangesAsync(ct);

        var nombre = $"{personal.Nombres} {personal.ApellidoPaterno} {personal.ApellidoMaterno}".Trim();

        return new LoginResponseDto(token, personal.Curp, nombre, personal.Rol, expira);
    }

    public async Task CambiarPasswordAsync(string curp, CambiarPasswordDto dto, CancellationToken ct = default)
    {
        var personal = await _repo.GetByCurpAsync(curp, ct)
            ?? throw new KeyNotFoundException("Personal no encontrado");

        if (!BCrypt.Net.BCrypt.Verify(dto.PasswordActual, personal.PasswordHash))
            throw new UnauthorizedAccessException("La contraseña actual es incorrecta");

        personal.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordNueva);
        _repo.Update(personal);
        await _uow.SaveChangesAsync(ct);
    }
}