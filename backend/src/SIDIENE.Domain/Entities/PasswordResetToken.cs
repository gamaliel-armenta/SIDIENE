namespace SIDIENE.Domain.Entities;

public class PasswordResetToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Curp { get; set; } = string.Empty;
    public string CodigoHash { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public DateTime ExpiraEn { get; set; }
    public bool Usado { get; set; }
    public int Intentos { get; set; }

    public Personal Personal { get; set; } = null!;
}