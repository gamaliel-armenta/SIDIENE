using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface ITutorService
    {
        Task<TutorResponseDto?> GetByCurpAsync(string curp);
        Task<IEnumerable<TutorResponseDto>> GetAllAsync(string? searchQuery);
        Task<IEnumerable<TutorResponseDto>> GetByStudentCurpAsync(string studentCurp);
        Task<TutorResponseDto> CreateAsync(TutorCreateDto dto);
        Task<TutorResponseDto> UpdateAsync(string curp, TutorUpdateDto dto);
        Task DeleteAsync(string curp);
    }
}