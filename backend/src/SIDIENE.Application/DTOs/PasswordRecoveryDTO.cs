namespace SIDIENE.Application.DTOs;

public record SolicitarRecuperacionDto(string Correo);

public record ConfirmarRecuperacionDto(string Correo, string Codigo, string NuevaPassword);

public record RecuperacionPasswordEmailDto(
    string DestinatarioEmail,
    string DestinatarioNombre,
    string Codigo,
    int MinutosExpiracion
);