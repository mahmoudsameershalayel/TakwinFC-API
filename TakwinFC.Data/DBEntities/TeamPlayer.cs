using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class TeamPlayer : AuditableEntity
{
    public int TeamId { get; set; }
    public int PlayerId { get; set; }
    public int? SquadNumber { get; set; }
    public string? Position { get; set; }
    public DateTime? JoinDate { get; set; }

    // Navigation properties
    public virtual Team Team { get; set; } = null!;
    public virtual Player Player { get; set; } = null!;
}
