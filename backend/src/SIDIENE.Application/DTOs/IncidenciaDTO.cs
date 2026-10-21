namespace SIDIENE.Application.DTOs;

public record IncidenciaDto(
    int Id,
    string Folio,
    string CodigoVerificacion,
    string EstudianteCurp,
    int MotivoId,
    string MotivoDescripcion,      // "Retraso en la llegada..."
    string MotivoCodigo,           // "RETRASO"
    string MotivoCategoria,        // "Asistencia"
    string Descripcion,
    string NivelSeveridad,
    string Estado,
    string PersonalRegistro,
    DateTime Fecha,
    string? FolioExpediente,
    List<AcuerdoDto> Acuerdos
);

public record AcuerdoDto(
    int Id,
    string Descripcion,
    string Estatus,
    DateTime FechaCreacion
);

public record CrearIncidenciaDto(
    string EstudianteCurp,
    int MotivoId,                  // ← cambiado: int, no string
    string Descripcion,
    string NivelSeveridad,
    string PersonalRegistro
);

public record CrearAcuerdoDto(
    string Descripcion,
    string Estatus
);