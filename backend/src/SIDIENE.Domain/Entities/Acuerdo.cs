namespace SIDIENE.Domain.Entities;

public class Acuerdo
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ABIERTO"; // ABIERTO, EN_PROCESO, COMPLETADO
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public int IncidenciaId { get; set; }

    // Navegación
    public Incidencia Incidencia { get; set; } = null!;
}