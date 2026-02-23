using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class DevelopmentPlan : AuditableEntity
{
    public int PlayerId { get; set; }
    public int? CoachId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Goals { get; set; }
    public string? Status { get; set; }

    // Navigation properties
    public virtual Player Player { get; set; } = null!;
    public virtual Coach? Coach { get; set; }
}
