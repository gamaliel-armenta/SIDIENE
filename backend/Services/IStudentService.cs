using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface IStudentService
    {
        Task<StudentResponseDto?> GetByCurpAsync(string curp);
        Task<IEnumerable<StudentResponseDto>> GetAllAsync(string? searchQuery, string? grado, string? grupo);
        Task<StudentResponseDto> CreateAsync(StudentCreateDto dto);
        Task<StudentResponseDto> UpdateAsync(string curp, StudentUpdateDto dto);
        Task DeleteAsync(string curp);
        Task<object> UploadPdfAsync(IFormFile file);
    }
}