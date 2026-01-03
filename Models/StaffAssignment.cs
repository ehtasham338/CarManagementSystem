using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagmentSystem.Models
{
    public class StaffAssignment
    {
        [Key]
        
        public int AssignmentId { get; set; }

        // FK → Staff table
        // FK → Staff table
        public int StaffId { get; set; }  // <-- check this
        public Staff Staff { get; set; } = null!;

        // FK → ServiceRequests
        public int RequestId { get; set; }
        public ServiceRequests ServiceRequest { get; set; } = null!;

        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }
}
