using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface IIncidentService
    {
        Task<IncidentResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<IncidentResponseDto>> GetAllAsync(string? fecha, string? nombre, string? severidad);
        Task<IncidentResponseDto> CreateAsync(IncidentCreateDto dto);
        Task<IncidentResponseDto> UpdateAsync(int id, IncidentUpdateDto dto);
        Task DeleteAsync(int id);
    }
}