using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class InvoiceLineItem : AuditableEntity
{
    public int InvoiceId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }

    // Navigation properties
    public virtual Invoice Invoice { get; set; } = null!;
}
