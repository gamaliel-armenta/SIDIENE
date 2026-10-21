namespace SIDIENE.Domain.Entities;

public class EventoCanalizacion
{
    public int Id { get; set; }
    public string CanalizacionFolio { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = "info"; // info, success, warning, danger
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    // Navegación
    public Canalizacion Canalizacion { get; set; } = null!;
}