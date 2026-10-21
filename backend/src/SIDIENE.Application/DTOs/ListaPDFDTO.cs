namespace SIDIENE.Application.DTOs;

// ============================================================
// LISTA DE ESTUDIANTES
// ============================================================
public record EstudianteListaPdfDto(
    DateTime FechaGeneracion,
    string? FiltroDescripcion,
    List<EstudianteListItemDto> Estudiantes
);

public record EstudianteListItemDto(
    string Curp,
    string NombreCompleto,
    string Grado,
    string Grupo,
    string Estado,
    string Tecnologia,
    DateTime FechaIngreso
);

// ============================================================
// LISTA DE PERSONAL
// ============================================================
public record PersonalListaPdfDto(
    DateTime FechaGeneracion,
    string? FiltroDescripcion,
    List<PersonalListItemDto> Personal
);

public record PersonalListItemDto(
    string Curp,
    string NombreCompleto,
    string Rol,
    string Estado,
    string Telefono,
    string Correo
);

// ============================================================
// LISTA DE INCIDENCIAS
// ============================================================
public record IncidenciaListaPdfDto(
    DateTime FechaGeneracion,
    string? FiltroDescripcion,
    List<IncidenciaListItemDto> Incidencias
);

public record IncidenciaListItemDto(
    string Folio,
    string EstudianteCurp,
    string Motivo,
    string Categoria,
    string Severidad,
    string Estado,
    string PersonalRegistro,
    DateTime Fecha
);

// ============================================================
// LISTA DE CANALIZACIONES
// ============================================================
public record CanalizacionListaPdfDto(
    DateTime FechaGeneracion,
    string? FiltroDescripcion,
    List<CanalizacionListItemDto> Canalizaciones
);

public record CanalizacionListItemDto(
    string Folio,
    string EstudianteCurp,
    string EstudianteNombre,
    string Departamento,
    string PersonaRecibe,
    string Motivo,
    string Estado,
    DateTime FechaCreacion,
    DateTime FechaUltimaActualizacion
);