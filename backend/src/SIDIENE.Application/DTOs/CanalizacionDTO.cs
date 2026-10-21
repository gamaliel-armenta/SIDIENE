namespace SIDIENE.Application.DTOs;

public record CanalizacionDto(
    string Folio,
    string CodigoVerificacion,
    string EstudianteCurp,
    string EstudianteNombre,
    string Motivo,
    string Departamento,
    string PersonaRecibe,
    string Estado,
    DateTime FechaCreacion,
    DateTime FechaUltimaActualizacion,
    List<EventoCanalizacionDto> Timeline
);

public record EventoCanalizacionDto(
    int Id,
    string Titulo,
    string Descripcion,
    string Tipo,
    DateTime Fecha
);

public record CrearCanalizacionDto(
    string EstudianteCurp,
    string Motivo,
    string Departamento,
    string PersonaRecibe
);

public record AgregarEventoDto(
    string Titulo,
    string Descripcion,
    string Tipo
);