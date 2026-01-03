using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly ApplicationDbContext _context;

        public CarRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            return await _context.Cars.Include(c => c.User).ToListAsync();
        }

        public async Task<Car> GetByIdAsync(int id)
        {
            return await _context.Cars.Include(c => c.User)
                                      .FirstOrDefaultAsync(c => c.CarId == id)
                   ?? throw new KeyNotFoundException($"Car with id {id} not found.");
        }

        public async Task<IEnumerable<Car>> GetByUserIdAsync(string userId)
        {
            return await _context.Cars.Where(c => c.UserId == userId).ToListAsync();
        }

        public async Task AddAsync(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Car car)
        {
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var car = await GetByIdAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
        }
    }
}
