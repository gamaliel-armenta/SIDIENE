namespace SIDIENE.Application.DTOs;

public record VerificacionResultDto(
    string Codigo,
    string Tipo,
    string Folio,
    DateTime FechaEmision,
    string Estado,
    string EstudianteNombre,
    string EstudianteCurp
);