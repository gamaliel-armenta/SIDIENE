namespace SIDIENE.Domain.Entities;

public class Personal
{
    public string Curp { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Estado { get; set; } = "ACTIVO";
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

    // Auth — estas dos son las que faltan
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime? UltimoLogin { get; set; }
}