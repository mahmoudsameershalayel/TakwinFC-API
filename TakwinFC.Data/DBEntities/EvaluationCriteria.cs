using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class EvaluationCriteria : AuditableEntity
{
    public string? Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<EvaluationScore> EvaluationScores { get; set; } = new List<EvaluationScore>();
}
