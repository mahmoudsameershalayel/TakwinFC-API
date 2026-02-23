using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;

namespace TakwinFC.Infrastructure.Data.Seed
{
    public static class SuperAdminSeeder
    {
        public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager)
        {
            var email = "admin@takwinfc.com";

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null) return;

            var superAdmin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(superAdmin, "Admin@12345");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            }
            else
            {
                throw new Exception(
                    $"Failed to create SuperAdmin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}