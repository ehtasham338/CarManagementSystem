using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Repositories
{
    public interface ICarRepository
    {
        Task<IEnumerable<Car>> GetAllAsync();
        Task<Car> GetByIdAsync(int id);

        Task<IEnumerable<Car>> GetByUserIdAsync(string userId);
        Task AddAsync(Car car);
        Task UpdateAsync(Car car);
        Task DeleteAsync(int id);
    }
}
