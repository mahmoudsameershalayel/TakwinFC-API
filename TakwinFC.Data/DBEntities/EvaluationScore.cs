using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class EvaluationScore : AuditableEntity
{
    public int EvaluationId { get; set; }
    public int CriterionId { get; set; }
    public decimal? Score { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public virtual PlayerEvaluation Evaluation { get; set; } = null!;
    public virtual EvaluationCriteria Criterion { get; set; } = null!;
}
