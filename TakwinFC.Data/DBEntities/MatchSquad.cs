using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class MatchSquad : AuditableEntity
{
    public int MatchId { get; set; }
    public int PlayerId { get; set; }
    public bool IsStarting { get; set; }
    public string? Position { get; set; }
    public decimal? PlayerRating { get; set; }

    // Navigation properties
    public virtual Match Match { get; set; } = null!;
    public virtual Player Player { get; set; } = null!;
}
