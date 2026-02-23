using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class Coach : AuditableEntity
{
    public int AcademyId { get; set; }
    public string? UserId { get; set; }
    public string? Specialization { get; set; }
    public string? LicenseType { get; set; }
    public DateTime? HireDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<TeamCoach> TeamCoaches { get; set; } = new List<TeamCoach>();
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    public virtual ICollection<SessionTemplate> SessionTemplates { get; set; } = new List<SessionTemplate>();
    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();
    public virtual ICollection<DevelopmentPlan> DevelopmentPlans { get; set; } = new List<DevelopmentPlan>();
}
