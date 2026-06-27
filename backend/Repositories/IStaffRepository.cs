using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public interface IStaffRepository
    {
        // Para login
        Task<Staff?> GetByTelefonoAsync(string telefono);

        // CRUD completo
        Task<Staff?> GetByCurpAsync(string curp);
        Task<IEnumerable<Staff>> GetAllAsync(string? searchQuery, string? rol);
        Task AddAsync(Staff staff);
        Task UpdateAsync(Staff staff);
        Task DeleteAsync(string curp);
        Task SaveChangesAsync();
    }
}