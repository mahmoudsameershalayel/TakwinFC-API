using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class TeamCoach : AuditableEntity
{
    public int TeamId { get; set; }
    public int CoachId { get; set; }
    public string? RoleType { get; set; }
    public bool IsPrimary { get; set; }

    // Navigation properties
    public virtual Team Team { get; set; } = null!;
    public virtual Coach Coach { get; set; } = null!;
}
