namespace SIDIENE.Domain.Entities;

public class TutorEstudiante
{
    public string TutorCurp { get; set; } = string.Empty;
    public string EstudianteCurp { get; set; } = string.Empty;

    // Navegación
    public Tutor Tutor { get; set; } = null!;
    public Estudiante Estudiante { get; set; } = null!;
}