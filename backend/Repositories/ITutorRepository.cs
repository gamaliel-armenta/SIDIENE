using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public interface ITutorRepository
    {
        Task<Tutor?> GetByCurpAsync(string curp);
        Task<IEnumerable<Tutor>> GetAllAsync(string? searchQuery);
        Task<IEnumerable<Tutor>> GetByStudentCurpAsync(string studentCurp);
        Task AddAsync(Tutor tutor);
        Task UpdateAsync(Tutor tutor);
        Task DeleteAsync(string curp);
        Task SaveChangesAsync();
        Task AddTutorStudentRelationAsync(string tutorCurp, string studentCurp);
        Task RemoveTutorStudentRelationAsync(string tutorCurp, string studentCurp);
    }
}