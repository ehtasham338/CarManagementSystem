using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace CarManagmentSystem.Repositories
{
    public interface IUserRepository
    {
        // IdentityUser ya ApplicationUser ke saath kaam kar rahe hain
        Task<IEnumerable<ApplicationUser>> GetAllAsync();
        Task<ApplicationUser> GetByIdAsync(string id); // Id is string in Identity
        Task AddAsync(ApplicationUser user, string password); // Add user with password
        Task UpdateAsync(ApplicationUser user);
        Task DeleteAsync(string id);
    }
}
