using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Repositories
{
    public interface IServiceTypeRepository
    {
        Task<IEnumerable<ServiceType>> GetAllAsync();
        Task<ServiceType?> GetByIdAsync(int id);
        Task AddAsync(ServiceType serviceType);
        Task UpdateAsync(ServiceType serviceType);
        Task DeleteAsync(int id);
    }
}
