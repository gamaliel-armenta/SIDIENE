namespace SIDIENE.Domain.Entities;

public class Parentesco
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;

    // Navegación
    public ICollection<Tutor> Tutores { get; set; } = new List<Tutor>();
}