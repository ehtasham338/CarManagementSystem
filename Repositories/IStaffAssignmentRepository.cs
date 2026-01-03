using CarManagmentSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarManagmentSystem.Repositories
{
    public interface IStaffAssignmentRepository
    {
        // Admin → assign staff
        Task AddAsync(StaffAssignment assignment);
        


        // Staff → dashboard (UserId based)
        Task<IEnumerable<StaffAssignment>> GetAssignmentsByStaffUserIdAsync(string userId);

        // Single assignment (status update)
        Task<StaffAssignment?> GetByIdAsync(int assignmentId);

        // Staff → status + notes update
        Task UpdateStatusAsync(int assignmentId, string status, string? notes);
    }
}
