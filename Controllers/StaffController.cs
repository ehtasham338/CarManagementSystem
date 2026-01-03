using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using CarManagmentSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        private readonly IStaffAssignmentRepository _assignmentRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public StaffController(IStaffAssignmentRepository assignmentRepo, UserManager<ApplicationUser> userManager , ApplicationDbContext context)
        {
            _assignmentRepo = assignmentRepo;
            _userManager = userManager;
            _context = context;
        }

        // ================= DASHBOARD =================
        public IActionResult Dashboard()
        {
            return View(); // Welcome page only
        }

        // ================= ASSIGNED REQUESTS =================
        public async Task<IActionResult> AssignedRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var assignments = await _assignmentRepo.GetAssignmentsByStaffUserIdAsync(user!.Id);
            return View(assignments);
        }

        // ================= UPDATE STATUS =================
        [HttpGet]
        public async Task<IActionResult> UpdateStatusPage()
        {
            var user = await _userManager.GetUserAsync(User);
            var assignments = await _assignmentRepo.GetAssignmentsByStaffUserIdAsync(user!.Id);
            return View(assignments);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int assignmentId, string status)
        {
            // Assignment with request + staff load karo
            var assignment = await _context.StaffAssignments
                .Include(a => a.ServiceRequest)
                .Include(a => a.Staff)
                .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);

            if (assignment == null)
            {
                return NotFound();
            }

            // Update request status
            assignment.ServiceRequest.Status = status;

            
            if (status == "Completed")
            {
                assignment.Staff.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("UpdateStatusPage");
        }

        // ================= ADD NOTES =================
        [HttpGet]
        public async Task<IActionResult> AddNotesPage()
        {
            var user = await _userManager.GetUserAsync(User);
            var assignments = await _assignmentRepo.GetAssignmentsByStaffUserIdAsync(user!.Id);
            return View(assignments);
        }

        [HttpPost]
        public async Task<IActionResult> AddNotes(int assignmentId, string notes)
        {
            await _assignmentRepo.UpdateStatusAsync(assignmentId, "Working", notes);
            return RedirectToAction(nameof(AddNotesPage));
        }
    }
}
