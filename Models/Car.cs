using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarManagmentSystem.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [ValidateNever]
        public string? UserId { get; set; }

        [Required(ErrorMessage = "Car model is required.")]
        public string Model { get; set; } = null!;

        [Required(ErrorMessage = "Year is required.")]
        [Range(1900, 2100, ErrorMessage = "Enter a valid year.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Number Plate is required.")]
        public string NumberPlate { get; set; } = null!;

        [Required(ErrorMessage = "Engine Type is required.")]
        public string EngineType { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        [ValidateNever]
        public ApplicationUser User { get; set; } = null!;

        [ValidateNever]
        public ICollection<ServiceRequests> ServiceRequests { get; set; } = new List<ServiceRequests>();
    }
}
