using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly AppDbContext _context;
        public IncidentRepository(AppDbContext context) => _context = context;

        public async Task<Incidencia?> GetByIdAsync(int id) =>
            await _context.Incidencias
                .Include(i => i.Estudiante)
                .Include(i => i.Personal)
                .Include(i => i.Acuerdos)
                .FirstOrDefaultAsync(i => i.Id == id);

        public async Task<IEnumerable<Incidencia>> GetAllAsync(string? fecha, string? nombre, string? severidad)
        {
            var query = _context.Incidencias
                .Include(i => i.Estudiante)
                .Include(i => i.Personal)
                .AsQueryable();

            if (!string.IsNullOrEmpty(fecha) && DateTime.TryParse(fecha, out var dateFilter))
                query = query.Where(i => i.Fecha.Date == dateFilter.Date);
            if (!string.IsNullOrEmpty(severidad))
                query = query.Where(i => i.NivelSeveridad.ToUpper() == severidad.ToUpper());
            if (!string.IsNullOrEmpty(nombre))
            {
                var estudiantes = await _context.Students
                    .Where(s => s.Nombres.Contains(nombre))
                    .Select(s => s.Curp)
                    .ToListAsync();
                query = query.Where(i => estudiantes.Contains(i.IdEstudiante));
            }
            return await query.ToListAsync();
        }

        public async Task AddAsync(Incidencia incidencia) => await _context.Incidencias.AddAsync(incidencia);
        public Task UpdateAsync(Incidencia incidencia) { _context.Incidencias.Update(incidencia); return Task.CompletedTask; }
        public async Task DeleteAsync(int id)
        {
            var incidencia = await GetByIdAsync(id);
            if (incidencia != null) _context.Incidencias.Remove(incidencia);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}