using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public interface IIncidentRepository
    {
        Task<Incidencia?> GetByIdAsync(int id);
        Task<IEnumerable<Incidencia>> GetAllAsync(string? fecha, string? nombre, string? severidad);
        Task AddAsync(Incidencia incidencia);
        Task UpdateAsync(Incidencia incidencia);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}