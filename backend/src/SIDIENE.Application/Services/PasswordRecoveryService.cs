using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class PasswordRecoveryService : IPasswordRecoveryService
{
    private readonly IPersonalRepository _personalRepo;
    private readonly IPasswordResetTokenRepository _tokenRepo;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _config;

    public PasswordRecoveryService(
        IPersonalRepository personalRepo,
        IPasswordResetTokenRepository tokenRepo,
        IEmailService emailService,
        IUnitOfWork uow,
        IConfiguration config)
    {
        _personalRepo = personalRepo;
        _tokenRepo = tokenRepo;
        _emailService = emailService;
        _uow = uow;
        _config = config;
    }

    private int CodeExpirationMinutes => int.Parse(_config["PasswordRecovery:CodeExpirationMinutes"] ?? "15");
    private int CodeLength => int.Parse(_config["PasswordRecovery:CodeLength"] ?? "6");
    private int MaxAttempts => int.Parse(_config["PasswordRecovery:MaxAttempts"] ?? "5");

    public async Task SolicitarCodigoAsync(SolicitarRecuperacionDto dto, CancellationToken ct = default)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();
        var persona = await _personalRepo.GetByCorreoAsync(correo, ct);

        if (persona is null) return;

        if (persona.Estado != "ACTIVO")
            throw new InvalidOperationException("La cuenta no está activa. Contacta al administrador.");

        await _tokenRepo.InvalidarActivosAsync(persona.Curp, ct);

        var codigo = GenerarCodigo(CodeLength);
        var token = new PasswordResetToken
        {
            Curp = persona.Curp,
            CodigoHash = HashearCodigo(codigo),
            ExpiraEn = DateTime.UtcNow.AddMinutes(CodeExpirationMinutes)
        };

        await _tokenRepo.AddAsync(token, ct);
        await _uow.SaveChangesAsync(ct);

        var nombre = $"{persona.Nombres} {persona.ApellidoPaterno}".Trim();
        await _emailService.NotificarRecuperacionPasswordAsync(
            new RecuperacionPasswordEmailDto(
                DestinatarioEmail: persona.Correo,
                DestinatarioNombre: nombre,
                Codigo: codigo,
                MinutosExpiracion: CodeExpirationMinutes),
            ct);
    }

    public async Task ConfirmarRecuperacionAsync(ConfirmarRecuperacionDto dto, CancellationToken ct = default)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();
        var persona = await _personalRepo.GetByCorreoAsync(correo, ct)
            ?? throw new InvalidOperationException("Código inválido o expirado.");

        if (!PasswordEsValida(dto.NuevaPassword))
            throw new InvalidOperationException(
                "La contraseña debe tener mínimo 8 caracteres, con mayúscula, minúscula y número.");

        var hash = HashearCodigo(dto.Codigo.Trim());
        var token = await _tokenRepo.GetByCurpYCodigoAsync(persona.Curp, hash, ct)
            ?? throw new InvalidOperationException("Código inválido o expirado.");

        if (token.ExpiraEn < DateTime.UtcNow)
            throw new InvalidOperationException("El código ha expirado. Solicita uno nuevo.");

        if (token.Intentos >= MaxAttempts)
            throw new InvalidOperationException("Demasiados intentos. Solicita un nuevo código.");

        token.Intentos++;
        token.Usado = true;

        persona.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevaPassword);

        _tokenRepo.Update(token);
        _personalRepo.Update(persona);
        await _uow.SaveChangesAsync(ct);
    }

    private static string GenerarCodigo(int longitud)
    {
        var max = (int)Math.Pow(10, longitud);
        var valor = RandomNumberGenerator.GetInt32(0, max);
        return valor.ToString(new string('0', longitud));
    }

    private static string HashearCodigo(string codigo)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(codigo));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static bool PasswordEsValida(string pwd) =>
        pwd.Length >= 8 &&
        pwd.Any(char.IsUpper) &&
        pwd.Any(char.IsLower) &&
        pwd.Any(char.IsDigit);
}