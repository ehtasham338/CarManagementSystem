using System.Threading.Tasks;
using CarManagmentSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace CarManagmentSystem.Data
{
    public static class SeedData
    {
        // ===== 1Roles Seed =====
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Staff", "User" };

            foreach (var role in roles)
            {
                // Agar role already nahi hai, create karo
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        // ===== 2️⃣ Admin User Seed =====
        public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@example.com";

            // Agar admin already nahi hai
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Ali Khan"
                };

                // Admin user create karo (password: Admin@123)
                var result = await userManager.CreateAsync(admin, "Admin@123");

                if (result.Succeeded)
                {
                    // Admin role assign karo
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}
