using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Repositories
{
    public interface IStaffRepository
    {
        Task<IEnumerable<Staff>> GetAllAsync();
        Task<Staff?> GetByUserIdAsync(string userId);
        Task UpdateAsync(Staff staff);
    }
}
