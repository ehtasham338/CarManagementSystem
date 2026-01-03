using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CarManagmentSystem.Models;

namespace CarManagmentSystem.Models
{
    public class ServiceType
    {
        [Key]
        public int ServiceTypeId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation Property
        public ICollection<ServiceRequests> ServiceRequests { get; set; } = new List<ServiceRequests>();
    }
}
