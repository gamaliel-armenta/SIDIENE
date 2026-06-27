using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.Models;

namespace SidieneApi.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly AppDbContext _context;
        public StaffRepository(AppDbContext context) => _context = context;

        public async Task<Staff?> GetByTelefonoAsync(string telefono) =>
            await _context.Staff.FirstOrDefaultAsync(s => s.Telefono == telefono);

        public async Task<Staff?> GetByCurpAsync(string curp) =>
            await _context.Staff.FirstOrDefaultAsync(s => s.Curp == curp);

        public async Task<IEnumerable<Staff>> GetAllAsync(string? searchQuery, string? rol)
        {
            var query = _context.Staff.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery))
                query = query.Where(s => s.Nombres.Contains(searchQuery) || s.Curp.Contains(searchQuery));
            if (!string.IsNullOrEmpty(rol))
            {
                var roles = rol.Split(',');
                query = query.Where(s => roles.Contains(s.Rol));
            }
            return await query.ToListAsync();
        }

        public async Task AddAsync(Staff staff) => await _context.Staff.AddAsync(staff);
        public Task UpdateAsync(Staff staff) { _context.Staff.Update(staff); return Task.CompletedTask; }
        public async Task DeleteAsync(string curp)
        {
            var staff = await GetByCurpAsync(curp);
            if (staff != null) _context.Staff.Remove(staff);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}