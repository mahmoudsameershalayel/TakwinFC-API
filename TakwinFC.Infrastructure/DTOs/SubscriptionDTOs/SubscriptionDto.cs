using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DTOs.SubscriptionDTOs
{
    public class SubscriptionDto
    {
        public int Id { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysRemaining { get; set; }
        public bool AutoRenew { get; set; }
        public BillingCycle BillingCycle { get; set; }
        public SubscriptionPlanDto Plan { get; set; } = new();
    }
}
