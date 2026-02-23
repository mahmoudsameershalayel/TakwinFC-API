using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DTOs.SubscriptionDTOs
{
    public class SubscriptionPlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public SubscriptionPlanType Type { get; set; }
        public decimal Price { get; set; }
        public decimal PriceYearly { get; set; }
        public PlanFeaturesDto Features { get; set; } = new();
    }
}
