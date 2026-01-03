using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace CarManagmentSystem.Repositories
{
    public class StaffAssignmentRepository : IStaffAssignmentRepository
    {
        private readonly ApplicationDbContext _context;

        public StaffAssignmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Admin → Assign staff to request
        public async Task AddAsync(StaffAssignment assignment)
        {
            _context.StaffAssignments.Add(assignment);
            await _context.SaveChangesAsync();
        }

        // 🔹 Staff → Apni assigned requests (UserId based)
        public async Task<IEnumerable<StaffAssignment>> GetAssignmentsByStaffUserIdAsync(string userId)
        {
            return await _context.StaffAssignments
                .Include(sa => sa.Staff)
                    .ThenInclude(s => s.User)
                .Include(sa => sa.ServiceRequest)
                    .ThenInclude(sr => sr.User)
                .Include(sa => sa.ServiceRequest)
                    .ThenInclude(sr => sr.Car)
                .Include(sa => sa.ServiceRequest)
                    .ThenInclude(sr => sr.ServiceType) 
                .Where(sa => sa.Staff.UserId == userId)
                .ToListAsync();
        }

        // 🔹 Single assignment detail (status update ke liye)
        public async Task<StaffAssignment?> GetByIdAsync(int assignmentId)
        {
            return await _context.StaffAssignments
                .Include(sa => sa.ServiceRequest)
                .FirstOrDefaultAsync(sa => sa.AssignmentId  == assignmentId);
        }

        // 🔹 Staff → Status update + notes
        public async Task UpdateStatusAsync(int assignmentId, string status, string? notes)
        {
            var assignment = await _context.StaffAssignments
                .Include(sa => sa.ServiceRequest)
                .FirstOrDefaultAsync(sa => sa.AssignmentId == assignmentId);

            if (assignment != null)
            {
                assignment.ServiceRequest.Status = status;

                if (!string.IsNullOrEmpty(notes))
                {
                    assignment.ServiceRequest.Notes = notes;
                }

                if (status == "Completed")
                {
                    assignment.ServiceRequest.CompletedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
            }
        }
    }
}
