namespace SIDIENE.Domain.Entities;

public class Expediente
{
    public string Folio { get; set; } = string.Empty;    // PK
    public string EstudianteCurp { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // Navegación
    public Estudiante Estudiante { get; set; } = null!;
    public string CodigoVerificacion { get; set; } = Guid.NewGuid().ToString("N");
}