namespace SIDIENE.Domain.Entities;

public class Canalizacion
{
    public string Folio { get; set; } = string.Empty;
    public string EstudianteCurp { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string PersonaRecibe { get; set; } = string.Empty;
    public string CodigoVerificacion { get; set; } = Guid.NewGuid().ToString("N");
    public string Estado { get; set; } = "REGISTRADA";
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaUltimaActualizacion { get; set; } = DateTime.UtcNow;

    // Navegación
    public Estudiante Estudiante { get; set; } = null!;
    public ICollection<EventoCanalizacion> Timeline { get; set; } = new List<EventoCanalizacion>();
}