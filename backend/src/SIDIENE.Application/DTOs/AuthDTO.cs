namespace SIDIENE.Application.DTOs;

public record LoginDto(string Curp, string Password);

public record LoginResponseDto(
    string Token,
    string Curp,
    string NombreCompleto,
    string Rol,
    DateTime Expira
);

public record CambiarPasswordDto(string PasswordActual, string PasswordNueva);