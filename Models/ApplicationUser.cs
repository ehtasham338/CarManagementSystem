using Microsoft.AspNetCore.Identity;
using CarManagmentSystem.Models;
namespace CarManagmentSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public ICollection<ServiceRequests> ServiceRequests { get; set; } = new List<ServiceRequests>();



    }
}
