using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.Data.Seed
{
    public static class SubscriptionPlanSeeder
    {
        public static async Task SeedAsync(TakwinFCDbContext context)
        {
            if (await context.SubscriptionPlans.AnyAsync())
                return;

            var plans = new List<SubscriptionPlan>
            {
                new SubscriptionPlan
                {
                    Name = "Free",
                    NameAr = "مجاني",
                    Type = SubscriptionPlanType.Free,
                    Price = 0,
                    PriceYearly = 0,
                    MaxPlayers = 50,
                    MaxTeams = 3,
                    MaxCoaches = 2,
                    StorageGB = 1, // 500MB ≈ 1GB (rounded)
                    ReportsType = ReportsType.Basic,
                    SupportType = SupportType.Email,
                    AdvancedAnalytics = false,
                    AIFeatures = false,
                    CustomBranding = false,
                    APIAccess = false,
                    IsPopular = false,
                    Description = "Basic plan for small academies",
                    DescriptionAr = "خطة أساسية للأكاديميات الصغيرة"
                },

                new SubscriptionPlan
                {
                    Name = "Basic",
                    NameAr = "أساسي",
                    Type = SubscriptionPlanType.Basic,
                    Price = 29,
                    PriceYearly = 299,
                    MaxPlayers = 200,
                    MaxTeams = 10,
                    MaxCoaches = 10,
                    StorageGB = 5,
                    ReportsType = ReportsType.Standard,
                    SupportType = SupportType.EmailChat,
                    AdvancedAnalytics = false,
                    AIFeatures = false,
                    CustomBranding = false,
                    APIAccess = false,
                    IsPopular = true,
                    Description = "Ideal for growing academies",
                    DescriptionAr = "مثالية للأكاديميات المتنامية"
                },

                new SubscriptionPlan
                {
                    Name = "Premium",
                    NameAr = "احترافي",
                    Type = SubscriptionPlanType.Premium,
                    Price = 79,
                    PriceYearly = 799,
                    MaxPlayers = 1000,
                    MaxTeams = 50,
                    MaxCoaches = 30,
                    StorageGB = 50,
                    ReportsType = ReportsType.Advanced,
                    SupportType = SupportType.Priority,
                    AdvancedAnalytics = true,
                    AIFeatures = true,
                    CustomBranding = true,
                    APIAccess = true,
                    IsPopular = false,
                    Description = "Advanced features for professional academies",
                    DescriptionAr = "ميزات متقدمة للأكاديميات الاحترافية"
                },

                new SubscriptionPlan
                {
                    Name = "Enterprise",
                    NameAr = "مؤسسات",
                    Type = SubscriptionPlanType.Enterprise,
                    Price = 199,
                    PriceYearly = 1999,
                    MaxPlayers = int.MaxValue,
                    MaxTeams = int.MaxValue,
                    MaxCoaches = int.MaxValue,
                    StorageGB = 200,
                    ReportsType = ReportsType.Custom,
                    SupportType = SupportType.Dedicated,
                    AdvancedAnalytics = true,
                    AIFeatures = true,
                    CustomBranding = true,
                    APIAccess = true,
                    IsPopular = false,
                    Description = "Custom solution for large organizations",
                    DescriptionAr = "حل مخصص للمؤسسات الكبيرة"
                }
            };

            await context.SubscriptionPlans.AddRangeAsync(plans);
            await context.SaveChangesAsync();
        }
    }
}