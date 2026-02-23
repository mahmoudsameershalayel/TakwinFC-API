using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;

namespace TakwinFC.Infrastructure.Data.Seed
{
    public static class RoleSeeder
    {
        private static readonly string[] Roles =
        {
            "SuperAdmin",
            "AcademyAdmin",
            "Coach",
            "Player",
            "Parent"
        };

        public static async Task SeedAsync(RoleManager<ApplicationRole> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new ApplicationRole
                    {
                        Name = role,
                        NormalizedName = role.ToUpper()
                    });
                }
            }
        }
    }
}