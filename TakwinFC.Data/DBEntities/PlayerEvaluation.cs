using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class PlayerEvaluation : AuditableEntity
{
    public int? AcademyId { get; set; }
    public int? PlayerId { get; set; }
    public string? EvaluatorId { get; set; }
    public string? EvaluationType { get; set; }
    public DateTime EvaluationDate { get; set; }
    public decimal? OverallRating { get; set; }
    public string? StrengthsSummary { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Player Player { get; set; } = null!;
    public virtual ApplicationUser Evaluator { get; set; } = null!;
    public virtual ICollection<EvaluationScore> Scores { get; set; } = new List<EvaluationScore>();
}
