namespace SIDIENE.Application.DTOs;

public record ExpedienteDto(
    string Folio,
    string EstudianteCurp,
    string EstudianteNombre,
    string Grado,
    string Grupo,
    DateTime FechaCreacion,
    int TotalIncidencias
);

public record ExpedienteDetalleDto(
    string Folio,
    string EstudianteCurp,
    string EstudianteNombre,
    string Grado,
    string Grupo,
    DateTime FechaCreacion,
    List<IncidenciaDto> Incidencias
);