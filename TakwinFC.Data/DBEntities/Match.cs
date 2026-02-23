using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class Match : AuditableEntity
{
    public int AcademyId { get; set; }
    public int TeamId { get; set; }
    public int? CoachId { get; set; }
    public string? Title { get; set; }
    public string? MatchType { get; set; }
    public DateTime MatchDate { get; set; }
    public int? FinalScoreOwn { get; set; }
    public int? FinalScoreOpponent { get; set; }
    public string? Status { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Team Team { get; set; } = null!;
    public virtual Coach? Coach { get; set; }
    public virtual ICollection<MatchSquad> Squad { get; set; } = new List<MatchSquad>();
    public virtual ICollection<MatchEvent> Events { get; set; } = new List<MatchEvent>();
}
