using CarManagmentSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Data
{
    public class IdentityOnlyDbContext : IdentityDbContext<ApplicationUser>
    {
        public IdentityOnlyDbContext(DbContextOptions<IdentityOnlyDbContext> options)
            : base(options)
        {
        }

        // Agar aap future me aur tables add karna chaho to yahan DbSet properties define karo
        // public DbSet<SomeEntity> SomeEntities { get; set; }
    }
}
