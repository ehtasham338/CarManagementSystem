using System;
using System.ComponentModel.DataAnnotations;

namespace CarManagmentSystem.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

       
        [Required]
        public int RequestId { get; set; }

        
        public ServiceRequests ServiceRequest { get; set; } = null!;

        
        [Required]
        public string UserId { get; set; } = null!;

       
        public ApplicationUser User { get; set; } = null!;

        // Feedback Data
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comments { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
