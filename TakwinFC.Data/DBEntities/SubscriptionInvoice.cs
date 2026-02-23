using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Common;
using TakwinFC.Data.Enums;

namespace TakwinFC.Data.DBEntities
{
    public class SubscriptionInvoice : AuditableEntity
    {
        public string? InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; }
        public string? DownloadURL { get; set; }

        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }
    }
}
