namespace SIDIENE.Application.DTOs;

// ============================================================
// COMÚN
// ============================================================
public record EstudiantePdfDto(
    string Curp,
    string NombreCompleto,
    string Grado,
    string Grupo,
    string Generacion,
    string Taller
);

public record AcuerdoPdfDto(
    int Id,
    string Descripcion,
    string Estatus,
    DateTime FechaCreacion
);

// ============================================================
// 1. EXPEDIENTE
// ============================================================
public record ExpedientePdfDto(
    string Folio,
    string CodigoVerificacion,
    DateTime FechaCreacion,
    EstudiantePdfDto Estudiante,
    List<IncidenciaPdfItemDto> Incidencias
);

public record IncidenciaPdfItemDto(
    int Id,
    string Motivo,
    string Descripcion,
    string NivelSeveridad,
    string Estado,
    DateTime Fecha,
    string PersonalRegistro,
    List<AcuerdoPdfDto> Acuerdos
);

// ============================================================
// 2. INCIDENCIA INDIVIDUAL
// ============================================================
public record IncidenciaIndividualPdfDto(
    int Id,
    string Folio,
    string FolioExpediente,
    string CodigoVerificacion,
    EstudiantePdfDto Estudiante,
    string Motivo,
    string Descripcion,
    string NivelSeveridad,
    string Estado,
    DateTime Fecha,
    string PersonalRegistro,
    List<AcuerdoPdfDto> Acuerdos
);

// ============================================================
// 3. TUTOR
// ============================================================
public record TutorPdfDto(
    string Curp,
    string NombreCompleto,
    string Parentesco,
    string Telefono,
    string? Email,
    List<EstudiantePdfDto> EstudiantesACargo
);

public record TutorListaPdfDto(
    DateTime FechaGeneracion,
    List<TutorPdfDto> Tutores
);

// ============================================================
// 4. CANALIZACIÓN
// ============================================================
public record CanalizacionPdfDto(
    string Folio,
    string CodigoVerificacion,
    EstudiantePdfDto Estudiante,
    string Motivo,
    string Departamento,
    string PersonaRecibe,
    string Estado,
    DateTime FechaCreacion,
    DateTime FechaUltimaActualizacion,
    List<EventoCanalizacionPdfDto> Timeline,
    List<AcuerdoPdfDto> Acuerdos
);

public record EventoCanalizacionPdfDto(
    int Id,
    string Titulo,
    string Descripcion,
    string Tipo,
    DateTime Fecha
);

// ============================================================
// PDF DE LISTADO DE EXPEDIENTES
// ============================================================
public record ExpedienteListaPdfDto(
    DateTime FechaGeneracion,
    string? FiltroDescripcion,
    List<ExpedienteListaItemDto> Expedientes
);

public record ExpedienteListaItemDto(
    string Folio,
    string EstudianteCurp,
    string EstudianteNombre,
    string Grado,
    string Grupo,
    int TotalIncidencias,
    DateTime FechaCreacion
);