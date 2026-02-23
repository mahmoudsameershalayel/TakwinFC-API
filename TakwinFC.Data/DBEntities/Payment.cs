using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class Payment : AuditableEntity
{
    public int AcademyId { get; set; }
    public int InvoiceId { get; set; }
    public string? RecordedById { get; set; }
    public string? ReceiptNumber { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Invoice Invoice { get; set; } = null!;
    public virtual ApplicationUser? RecordedBy { get; set; }
}
