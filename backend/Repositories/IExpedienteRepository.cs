using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public interface IExpedienteRepository
    {
        Task<Expediente?> GetByStudentCurpAsync(string curp);
        Task<Expediente?> GetByIdAsync(int id);
        Task AddAsync(Expediente expediente);
        Task SaveChangesAsync();
    }
}