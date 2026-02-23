using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class MatchEvent : AuditableEntity
{
    public int MatchId { get; set; }
    public string? EventType { get; set; }
    public int? MinuteOccurred { get; set; }
    public int? PlayerId { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public virtual Match Match { get; set; } = null!;
    public virtual Player? Player { get; set; }
}
