using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Common;
using TakwinFC.Data.Enums;

namespace TakwinFC.Data.DBEntities
{
    public class Subscription : AuditableEntity
    {
        public SubscriptionStatus? Status { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool AutoRenew { get; set; }
        public DateTime GracePeriodEndsAt { get; set; }
        public BillingCycle? BillingCycle { get; set; }

        public int AcademyId { get; set; }
        public Academy? Academy { get; set; }

        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan? SubscriptionPlan { get; set; }

        public virtual ICollection<SubscriptionInvoice> SubscriptionInvoices { get; set; } = new List<SubscriptionInvoice>();

    }
}
