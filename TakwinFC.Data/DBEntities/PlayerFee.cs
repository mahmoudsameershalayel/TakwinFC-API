using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class PlayerFee : AuditableEntity
{
    public int PlayerId { get; set; }
    public int FeePlanId { get; set; }
    public decimal? CustomAmount { get; set; }
    public DateTime? StartDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Player Player { get; set; } = null!;
    public virtual FeePlan FeePlan { get; set; } = null!;
}
