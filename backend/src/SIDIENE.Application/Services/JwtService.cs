using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;

namespace SIDIENE.Application.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config) => _config = config;

    public (string token, DateTime expira) GenerarToken(Personal personal)
    {
        var secret = _config["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret no configurado");

        var issuer = _config["Jwt:Issuer"] ?? "SIDIENE.Api";
        var audience = _config["Jwt:Audience"] ?? "SIDIENE.Client";
        var horas = int.TryParse(_config["Jwt:ExpirationHours"], out var h) ? h : 8;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expira = DateTime.UtcNow.AddHours(horas);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, personal.Curp),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, personal.Curp),
            new Claim(ClaimTypes.Name, $"{personal.Nombres} {personal.ApellidoPaterno}".Trim()),
            new Claim(ClaimTypes.Email, personal.Correo),
            new Claim(ClaimTypes.Role, personal.Rol),
            new Claim("curp", personal.Curp),
            new Claim("rol", personal.Rol),
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expira,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}