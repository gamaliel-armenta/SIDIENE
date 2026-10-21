namespace SIDIENE.Domain.Entities;

public class Incidencia
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;      // ← NUEVO
    public string EstudianteCurp { get; set; } = string.Empty;
    public int MotivoId { get; set; }
    public string CodigoVerificacion { get; set; } = Guid.NewGuid().ToString("N");
    public string Descripcion { get; set; } = string.Empty;
    public string NivelSeveridad { get; set; } = "Leve";
    public string Estado { get; set; } = "PENDIENTE";
    public string PersonalRegistro { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public Estudiante Estudiante { get; set; } = null!;
    public MotivoIncidencia? Motivo { get; set; }
    public ICollection<Acuerdo> Acuerdos { get; set; } = new List<Acuerdo>();
}