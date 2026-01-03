using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Repositories
{
    public class BillRepository : IBillRepository
    {
        private readonly ApplicationDbContext _context;

        public BillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bill>> GetAllAsync()
        {
            return await _context.Bills
                .Include(b => b.ServiceRequest)
                .ToListAsync();
        }

        public async Task<Bill> GetByIdAsync(int id)
        {
            var bill = await _context.Bills
                .Include(b => b.ServiceRequest)
                .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
                throw new KeyNotFoundException($"Bill with id {id} not found.");

            return bill;
        }

        public async Task AddAsync(Bill bill)
        {
            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Bill bill)
        {
            _context.Bills.Update(bill);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var bill = await GetByIdAsync(id);
            if (bill != null)
            {
                _context.Bills.Remove(bill);
                await _context.SaveChangesAsync();
            }
        }
    }
}
