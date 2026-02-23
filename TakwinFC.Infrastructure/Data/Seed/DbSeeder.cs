using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;
using Takwin.Infrastructure.Data;

namespace TakwinFC.Infrastructure.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var dbContext = scope.ServiceProvider.GetRequiredService<TakwinFCDbContext>();

            await RoleSeeder.SeedAsync(roleManager);
            await SuperAdminSeeder.SeedAsync(userManager);
            await SubscriptionPlanSeeder.SeedAsync(dbContext);
        }
    }
}