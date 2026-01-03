using System;
using System.Linq;
using System.Threading.Tasks;
using CarManagmentSystem.Data;
using CarManagmentSystem.Models;
using CarManagmentSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Controllers
{
    [Authorize(Roles = "User")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICarRepository _carRepository;
        private readonly IServiceRequestRepository _serviceRequestRepository;

        public CustomerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ICarRepository carRepository,
            IServiceRequestRepository serviceRequestRepository)
        {
            _context = context;
            _userManager = userManager;
            _carRepository = carRepository;
            _serviceRequestRepository = serviceRequestRepository;
        }


        public IActionResult Dashboard()
        {
            return View();
        }


        public async Task<IActionResult> MyCars()
        {
            string userId = _userManager.GetUserId(User);
            var cars = await _carRepository.GetByUserIdAsync(userId);
            return View(cars);
        }


        public IActionResult AddCar()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCar(Car car)
        {
            if (!ModelState.IsValid)
                return View(car);

            string userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("", "User not logged in.");
                return View(car);
            }

            car.UserId = userId;
            car.CreatedAt = DateTime.Now;

            try
            {
                await _carRepository.AddAsync(car);
                TempData["SuccessMessage"] = "Car added successfully!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving car: " + ex.Message);
                return View(car);
            }
        }

        public async Task<IActionResult> MyServiceRequests()
        {
            string userId = _userManager.GetUserId(User);
            Console.WriteLine("Current UserId: " + userId);
            var requests = await _serviceRequestRepository.GetByUserIdAsync(userId);
            return View(requests);
        }


        public async Task<IActionResult> CreateServiceRequest()
        {
            string userId = _userManager.GetUserId(User);

            var cars = await _context.Cars.Where(c => c.UserId == userId).ToListAsync();
            var serviceTypes = await _context.ServiceTypes.ToListAsync();

            var model = new CreateServiceRequestViewModel
            {
                Cars = cars.Select(c => new SelectListItem { Value = c.CarId.ToString(), Text = c.Model }),
                ServiceTypes = serviceTypes.Select(s => new SelectListItem { Value = s.ServiceTypeId.ToString(), Text = s.Name })
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateServiceRequest(CreateServiceRequestViewModel model)
        {
            string userId = _userManager.GetUserId(User);

            if (!ModelState.IsValid)
            {
                // Repopulate dropdowns if validation fails
                var cars = await _context.Cars.Where(c => c.UserId == userId).ToListAsync();
                var serviceTypes = await _context.ServiceTypes.ToListAsync();

                model.Cars = cars.Select(c => new SelectListItem { Value = c.CarId.ToString(), Text = c.Model });
                model.ServiceTypes = serviceTypes.Select(s => new SelectListItem { Value = s.ServiceTypeId.ToString(), Text = s.Name });

                return View(model);
            }

            // Create a new service request
            var request = new ServiceRequests
            {
                UserId = userId,
                CarId = model.CarId,
                ServiceTypeId = model.ServiceTypeId,
                Status = "Pending",
                RequestedDate = DateTime.Now
            };

            await _serviceRequestRepository.AddAsync(request);

            TempData["SuccessMessage"] = "Service request submitted successfully!";
            return RedirectToAction(nameof(MyServiceRequests));
        }

        // Feedback (GET)
        public async Task<IActionResult> Feedback(int id)
        {
            var request = await _context.ServiceRequests
                .Include(r => r.Car)
                .Include(r => r.Feedbacks)
                .FirstOrDefaultAsync(r => r.RequestId == id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        //  Feedback (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Feedback(int requestId, string comments, int rating)
        {
            var request = await _context.ServiceRequests
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                return NotFound();

            var feedback = new Feedback
            {
                RequestId = requestId,
                UserId = _userManager.GetUserId(User),
                Comments = comments,
                Rating = rating,
                CreatedDate = DateTime.Now
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyServiceRequests));
        }
    }
}
