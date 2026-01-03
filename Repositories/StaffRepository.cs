using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly ApplicationDbContext _context;

        public StaffRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Staff>> GetAllAsync()
        {
            return await _context.Staff
                .Include(s => s.User)
                .ToListAsync();
        }

        public async Task<Staff?> GetByUserIdAsync(string userId)
        {
            return await _context.Staff
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task UpdateAsync(Staff staff)
        {
            _context.Staff.Update(staff);
            await _context.SaveChangesAsync();
        }
    }
}
