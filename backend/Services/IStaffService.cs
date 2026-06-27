using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface IStaffService
    {
        Task<StaffResponseDto?> GetByCurpAsync(string curp);
        Task<IEnumerable<StaffResponseDto>> GetAllAsync(string? searchQuery, string? rol);
        Task<StaffResponseDto> CreateAsync(StaffCreateDto dto);
        Task<StaffResponseDto> UpdateAsync(string curp, StaffUpdateDto dto);
        Task DeleteAsync(string curp);
    }
}