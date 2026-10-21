namespace SIDIENE.Application.DTOs;

public record EstudianteDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Grado,
    string Grupo,
    string Estado,
    int AnioInicio,
    int AnioFin,
    string Tecnologia,
    DateTime FechaIngreso
);

public record CrearEstudianteDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Grado,
    string Grupo,
    int AnioInicio,
    int AnioFin,
    string Tecnologia
);

public record ActualizarEstudianteDto(
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Grado,
    string Grupo,
    string Tecnologia,
    string Estado
);

public record CambiarEstadoEstudianteDto(string NuevoEstado);