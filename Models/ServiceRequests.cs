using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarManagmentSystem.Models
{
    public class ServiceRequests
    {
        [Key]
        public int RequestId { get; set; }

        [ForeignKey("User")]
        public string? UserId { get; set; }

        [ValidateNever]
        public ApplicationUser User { get; set; } = null!;

        [Required(ErrorMessage = "Please select a car")]
        public int CarId { get; set; }

        [ValidateNever]
        public Car Car { get; set; } = null!;

        [Required(ErrorMessage = "Please select a service")]
        public int ServiceTypeId { get; set; }

        [ValidateNever]
        public ServiceType ServiceType { get; set; } = null!;

        public string Status { get; set; } = "Pending";
        public DateTime RequestedDate { get; set; } = DateTime.Now;
        public DateTime? CompletedDate { get; set; }

        [ValidateNever]
        public ICollection<Bill> Bills { get; set; } = new List<Bill>();

        [ValidateNever]
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        [ValidateNever]
        public ICollection<StaffAssignment> StaffAssignments { get; set; } = new List<StaffAssignment>();

        public string? Notes { get; set; }
    }
}
