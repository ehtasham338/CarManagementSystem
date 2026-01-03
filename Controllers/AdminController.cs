using System;
using System.Linq;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using CarManagmentSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IServiceRequestRepository _requestRepo;
        private readonly IStaffAssignmentRepository _assignmentRepo;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IServiceRequestRepository requestRepo,
            IStaffAssignmentRepository assignmentRepo,
            ApplicationDbContext context)
        {
            _requestRepo = requestRepo;
            _assignmentRepo = assignmentRepo;
            _context = context;
        }

        // ================= DASHBOARD =================
        public IActionResult Dashboard()
        {
            ViewBag.WelcomeMessage = "Welcome Admin!";
            return View();
        }

        // ================= VIEW REQUESTS =================
        public async Task<IActionResult> Requests()
        {
            var pendingRequests = await _requestRepo.GetPendingRequestsAsync();
            ViewBag.TotalRequests = (await _requestRepo.GetAllAsync()).Count();
            ViewBag.PendingRequests = pendingRequests.Count();
            return View(pendingRequests);
        }

        // ================= APPROVE / REJECT =================
        [HttpPost]
        public async Task<IActionResult> UpdateRequestStatus(int requestId, string status)
        {
            await _requestRepo.UpdateStatusAsync(requestId, status);
            return RedirectToAction(nameof(Requests));
        }

        // ================= ASSIGN STAFF (GET) =================
        public async Task<IActionResult> AssignStaff()
        {
            var requests = await _requestRepo.GetApprovedUnassignedRequestsAsync();

            // Available staff only
            var staff = await _context.Staff
                .Include(s => s.User)
                .Where(s => s.IsAvailable)
                .ToListAsync();

            ViewBag.StaffList = staff;

            return View(requests);
        }

        // ================= ASSIGN STAFF (POST) =================
        [HttpPost]
        public async Task<IActionResult> AssignStaff(int requestId, int staffId)
        {
            var staff = await _context.Staff.FindAsync(staffId);
            if (staff == null)
            {
                TempData["Error"] = "Staff not found";
                return RedirectToAction(nameof(AssignStaff));
            }

            var assignment = new StaffAssignment
            {
                RequestId = requestId,
                StaffId = staff.StaffId,
                AssignedDate = DateTime.Now
            };

            await _assignmentRepo.AddAsync(assignment);

            // Mark staff busy
            staff.IsAvailable = false;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AssignStaff));
        }
    }
}
