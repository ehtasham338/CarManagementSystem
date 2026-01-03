using System.Collections.Generic;
using System.Threading.Tasks;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<IEnumerable<ServiceRequests>> GetAllAsync();
        Task<ServiceRequests?> GetByIdAsync(int id);
        Task<IEnumerable<ServiceRequests>> GetByUserIdAsync(string userId);
        Task<IEnumerable<ServiceRequests>> GetPendingRequestsAsync();

        Task<IEnumerable<ServiceRequests>> GetApprovedUnassignedRequestsAsync();
        Task AddAsync(ServiceRequests request);
        Task UpdateAsync(ServiceRequests request);
        Task UpdateStatusAsync(int requestId, string status);
        Task DeleteAsync(int id);
    }
}
