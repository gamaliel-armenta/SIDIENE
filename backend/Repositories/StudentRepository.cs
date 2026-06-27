using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context) => _context = context;

        public async Task<Student?> GetByCurpAsync(string curp) =>
            await _context.Students.FirstOrDefaultAsync(s => s.Curp == curp);

        public async Task<IEnumerable<Student>> GetAllAsync(string? searchQuery, string? grado, string? grupo)
        {
            var query = _context.Students.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery))
                query = query.Where(s => s.Nombres.Contains(searchQuery) || s.Curp.Contains(searchQuery));
            if (!string.IsNullOrEmpty(grado))
                query = query.Where(s => s.Grado == grado);
            if (!string.IsNullOrEmpty(grupo))
                query = query.Where(s => s.Grupo == grupo);
            return await query.ToListAsync();
        }

        public async Task AddAsync(Student student) => await _context.Students.AddAsync(student);
        public Task UpdateAsync(Student student) { _context.Students.Update(student); return Task.CompletedTask; }
        public async Task DeleteAsync(string curp)
        {
            var student = await GetByCurpAsync(curp);
            if (student != null) _context.Students.Remove(student);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}