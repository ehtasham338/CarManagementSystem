using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Get all requests
        public async Task<IEnumerable<ServiceRequests>> GetAllAsync()
        {
            return await _context.ServiceRequests
                .Include(sr => sr.User)
                .Include(sr => sr.Car)
                .Include(sr => sr.ServiceType)
                .ToListAsync();
        }

        // 🔹 Get request by id
        public async Task<ServiceRequests?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.User)
                .Include(sr => sr.Car)
                .Include(sr => sr.ServiceType)
                .FirstOrDefaultAsync(sr => sr.RequestId == id);
        }

        // 🔹 Get requests by user
        public async Task<IEnumerable<ServiceRequests>> GetByUserIdAsync(string userId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Car)
                .Include(sr => sr.ServiceType)
                .Where(sr => sr.UserId == userId)
                .ToListAsync();
        }

        // 🔹 Pending requests (Admin)
        public async Task<IEnumerable<ServiceRequests>> GetPendingRequestsAsync()
        {
            return await _context.ServiceRequests
                .Include(sr => sr.User)
                .Include(sr => sr.Car)
                .Include(sr => sr.ServiceType)
                .Where(sr => sr.Status == "Pending")
                .ToListAsync();
        }

        // ✅ NEW METHOD (Admin → Assign Staff)
        public async Task<IEnumerable<ServiceRequests>> GetApprovedUnassignedRequestsAsync()
        {
            return await _context.ServiceRequests
                .Include(sr => sr.User)
                .Include(sr => sr.Car)
                .Include(sr => sr.ServiceType)
                .Include(sr => sr.StaffAssignments)
                .Where(sr =>
                    sr.Status == "Approved" &&
                    !sr.StaffAssignments.Any()
                )
                .ToListAsync();
        }

        // 🔹 Add new request
        public async Task AddAsync(ServiceRequests request)
        {
            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        // 🔹 Update request
        public async Task UpdateAsync(ServiceRequests request)
        {
            _context.ServiceRequests.Update(request);
            await _context.SaveChangesAsync();
        }

        // 🔹 Update request status
        public async Task UpdateStatusAsync(int requestId, string status)
        {
            var request = await _context.ServiceRequests.FindAsync(requestId);
            if (request != null)
            {
                request.Status = status;

                if (status == "Approved")
                    request.CompletedDate = System.DateTime.Now;

                await _context.SaveChangesAsync();
            }
        }

        // 🔹 Delete request
        public async Task DeleteAsync(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request != null)
            {
                _context.ServiceRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
        }
    }
}
