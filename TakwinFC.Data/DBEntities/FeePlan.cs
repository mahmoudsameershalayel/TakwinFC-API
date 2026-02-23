using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class FeePlan : AuditableEntity
{
    public int AcademyId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string? FeeType { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentFrequency { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ICollection<PlayerFee> PlayerFees { get; set; } = new List<PlayerFee>();
}
