namespace SIDIENE.Application.DTOs;

public record EmailMessageDto(
    string To,
    string Subject,
    string HtmlBody
);

public record IncidenciaEmailDto(
    string TutorEmail,
    string TutorNombre,
    string EstudianteNombre,
    string Motivo,
    string NivelSeveridad,
    string Descripcion,
    DateTime Fecha,
    string FolioExpediente
);