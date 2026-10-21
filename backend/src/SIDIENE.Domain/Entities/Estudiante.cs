namespace SIDIENE.Domain.Entities;

public class Estudiante
{
    public string Curp { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string Grado { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
    public string Estado { get; set; } = "ACTIVO";
    public int AnioInicio { get; set; }
    public int AnioFin { get; set; }
    public string Tecnologia { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
}