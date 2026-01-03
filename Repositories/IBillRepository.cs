using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Repositories
{
    public interface IBillRepository
    {
        Task<IEnumerable<Bill>> GetAllAsync();
        Task<Bill> GetByIdAsync(int id);
        Task AddAsync(Bill bill);
        Task UpdateAsync(Bill bill);
        Task DeleteAsync(int id);
    }
}
