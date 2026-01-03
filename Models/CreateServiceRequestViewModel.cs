using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarManagmentSystem.Models
{
    // Helper ViewModel for creating a service request
    public class CreateServiceRequestViewModel
    {
        [Required(ErrorMessage = "Please select a car")]
        public int CarId { get; set; }

        [Required(ErrorMessage = "Please select a service")]
        public int ServiceTypeId { get; set; }

        // Dropdown lists for the view
        public IEnumerable<SelectListItem> Cars { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ServiceTypes { get; set; } = new List<SelectListItem>();
    }
}
