// Services/IAuthService.cs
using SidieneApi.DTOs;

namespace SidieneApi.Services
{
public interface IAuthService
{
    Task<LoginResponseDto?> AuthenticateAsync(LoginDto dto);
}
}