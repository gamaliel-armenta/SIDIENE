namespace SIDIENE.Application.DTOs;

public record PersonalDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string Correo,
    string Rol,
    string Estado,
    DateTime FechaIngreso
);

public record CrearPersonalDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string Correo,
    string Rol,
    string Password   // ← NUEVO
);

public record ActualizarPersonalDto(
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string Correo,
    string Rol,
    string Estado
);

public record CambiarEstadoPersonalDto(string NuevoEstado);