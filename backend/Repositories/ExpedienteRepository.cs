using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public class ExpedienteRepository : IExpedienteRepository
    {
        private readonly AppDbContext _context;
        public ExpedienteRepository(AppDbContext context) => _context = context;

        public async Task<Expediente?> GetByStudentCurpAsync(string curp)
        {
            return await _context.Expedientes
                .Include(e => e.Estudiante)
                .Include(e => e.Incidencias)
                    .ThenInclude(i => i.Acuerdos)
                .FirstOrDefaultAsync(e => e.IdEstudiante == curp);
        }

        public async Task<Expediente?> GetByIdAsync(int id)
        {
            return await _context.Expedientes
                .Include(e => e.Estudiante)
                .Include(e => e.Incidencias)
                    .ThenInclude(i => i.Acuerdos)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Expediente expediente) => await _context.Expedientes.AddAsync(expediente);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}