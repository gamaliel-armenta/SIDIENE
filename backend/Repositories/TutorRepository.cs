using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public class TutorRepository : ITutorRepository
    {
        private readonly AppDbContext _context;
        public TutorRepository(AppDbContext context) => _context = context;

        public async Task<Tutor?> GetByCurpAsync(string curp) =>
            await _context.Tutors
                .Include(t => t.Parentesco)
                .Include(t => t.Estudiantes)
                .FirstOrDefaultAsync(t => t.Curp == curp);

        public async Task<IEnumerable<Tutor>> GetAllAsync(string? searchQuery)
        {
            var query = _context.Tutors
                .Include(t => t.Parentesco)
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery))
                query = query.Where(t => t.Nombres.Contains(searchQuery) || t.Curp.Contains(searchQuery));
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Tutor>> GetByStudentCurpAsync(string studentCurp)
        {
            return await _context.TutorEstudiantes
                .Where(te => te.CurpEstudiante == studentCurp)
                .Include(te => te.Tutor)
                    .ThenInclude(t => t.Parentesco)
                .Select(te => te.Tutor)
                .ToListAsync();
        }

        public async Task AddAsync(Tutor tutor) => await _context.Tutors.AddAsync(tutor);
        public Task UpdateAsync(Tutor tutor) { _context.Tutors.Update(tutor); return Task.CompletedTask; }
        public async Task DeleteAsync(string curp)
        {
            var tutor = await GetByCurpAsync(curp);
            if (tutor != null) _context.Tutors.Remove(tutor);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task AddTutorStudentRelationAsync(string tutorCurp, string studentCurp)
        {
            var relation = new TutorEstudiante { CurpTutor = tutorCurp, CurpEstudiante = studentCurp };
            _context.TutorEstudiantes.Add(relation);
        }

        public async Task RemoveTutorStudentRelationAsync(string tutorCurp, string studentCurp)
        {
            var relation = await _context.TutorEstudiantes
                .FirstOrDefaultAsync(te => te.CurpTutor == tutorCurp && te.CurpEstudiante == studentCurp);
            if (relation != null) _context.TutorEstudiantes.Remove(relation);
        }
    }
}