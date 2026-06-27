// Services/AuthService.cs
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace SidieneApi.Services
{
public class AuthService : IAuthService
{
    private readonly IStaffRepository _staffRepository;
    private readonly IConfiguration _configuration;
    public AuthService(IStaffRepository staffRepository, IConfiguration configuration)
    {
        _staffRepository = staffRepository;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> AuthenticateAsync(LoginDto dto)
    {
        var user = await _staffRepository.GetByTelefonoAsync(dto.Telefono);
        if (user == null || user.Estatus == "INACTIVO" || user.Estatus == "JUBILADO")
            return null;
        if (!BCrypt.Net.BCrypt.Verify(dto.Contrasenia, user.Contrasenia))
            return null;

        var token = GenerateJwtToken(user);
        return new LoginResponseDto
        {
            Success = true,
            Message = "Inicio de sesión exitoso",
            Token = token,
            User = new UserInfoDto
            {
                Curp = user.Curp,
                Nombres = user.Nombres,
                ApellidoPaterno = user.ApellidoPaterno,
                ApellidoMaterno = user.ApellidoMaterno,
                Rol = user.Rol,
                Telefono = user.Telefono,
                Estatus = user.Estatus
            }
        };
    }

    private string GenerateJwtToken(Staff user)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");


        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Curp),
            new Claim(ClaimTypes.Role, user.Rol),
            new Claim("nombreCompleto", $"{user.Nombres} {user.ApellidoPaterno}"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"]));
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}}