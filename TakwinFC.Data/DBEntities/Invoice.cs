using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class Invoice : AuditableEntity
{
    public int AcademyId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int PlayerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public string? Status { get; set; }

    public decimal Balance => TotalAmount - AmountPaid;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Player Player { get; set; } = null!;
    public virtual ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
