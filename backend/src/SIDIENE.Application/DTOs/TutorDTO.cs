namespace SIDIENE.Application.DTOs;

public record TutorDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string? Email,
    int ParentescoId,
    string Parentesco,
    List<string> Estudiantes
);

public record CrearTutorDto(
    string Curp,
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string? Email,
    int ParentescoId,
    List<string> Estudiantes
);

public record ActualizarTutorDto(
    string Nombres,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Telefono,
    string? Email,
    int ParentescoId,
    List<string> Estudiantes
);