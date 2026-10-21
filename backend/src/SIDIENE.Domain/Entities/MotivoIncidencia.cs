namespace SIDIENE.Domain.Entities;

public class MotivoIncidencia
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string NivelSeveridad { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }
}