using System.ComponentModel.DataAnnotations;
using CarManagmentSystem.Models;
namespace CarManagmentSystem
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }
        public int RequestId { get; set; }
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
        public DateTime? PaidDate { get; set; }

        // Navigation Property
        public ServiceRequests ServiceRequest { get; set; } = null!;
        public ApplicationUser User => ServiceRequest.User;
    }
}