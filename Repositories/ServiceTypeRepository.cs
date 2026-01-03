using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Repositories
{
    public class ServiceTypeRepository : IServiceTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceType>> GetAllAsync()
        {
            return await _context.ServiceTypes.ToListAsync();
        }

        public async Task<ServiceType> GetByIdAsync(int id)
        {
            var serviceType = await _context.ServiceTypes
                .FirstOrDefaultAsync(st => st.ServiceTypeId == id);

            if (serviceType == null)
                throw new KeyNotFoundException($"ServiceType with id {id} not found.");

            return serviceType;
        }
        public async Task AddAsync(ServiceType serviceType)
        {
            _context.ServiceTypes.Add(serviceType);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ServiceType serviceType)
        {
            _context.ServiceTypes.Update(serviceType);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var serviceType = await GetByIdAsync(id);
            if (serviceType != null)
            {
                _context.ServiceTypes.Remove(serviceType);
                await _context.SaveChangesAsync();
            }
        }
    }
}
