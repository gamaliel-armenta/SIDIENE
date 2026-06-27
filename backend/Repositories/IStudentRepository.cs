using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public interface IStudentRepository
    {
        Task<Student?> GetByCurpAsync(string curp);
        Task<IEnumerable<Student>> GetAllAsync(string? searchQuery, string? grado, string? grupo);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(string curp);
        Task SaveChangesAsync(); // Para persistir cambios
    }
}