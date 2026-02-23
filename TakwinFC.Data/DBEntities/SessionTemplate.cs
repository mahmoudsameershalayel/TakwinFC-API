using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class SessionTemplate : AuditableEntity
{
    public int AcademyId { get; set; }
    public int? CoachId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SessionPlan { get; set; }
    public bool IsShared { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Coach? Coach { get; set; }
}
