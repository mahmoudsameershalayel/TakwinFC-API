using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DTOs.SubscriptionDTOs
{
    public class SubscriptionInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; }
        public string? DownloadURL { get; set; }
    }
}
