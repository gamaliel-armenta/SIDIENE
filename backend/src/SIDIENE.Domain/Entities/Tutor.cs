namespace SIDIENE.Domain.Entities;

public class Tutor
{
    public string Curp { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Telefono { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int ParentescoId { get; set; }

    // Navegación
    public Parentesco Parentesco { get; set; } = null!;
    public ICollection<TutorEstudiante> Estudiantes { get; set; } = new List<TutorEstudiante>();
}