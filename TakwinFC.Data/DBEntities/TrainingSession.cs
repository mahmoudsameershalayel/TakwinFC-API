using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class TrainingSession : AuditableEntity
{
    public int AcademyId { get; set; }
    public int TeamId { get; set; }
    public int? CoachId { get; set; }
    public int? BranchId { get; set; }
    public string? Title { get; set; }
    public DateTime SessionDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? Status { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Team Team { get; set; } = null!;
    public virtual Coach? Coach { get; set; }
    public virtual Branch? Branch { get; set; }
    public virtual ICollection<SessionAttendance> Attendances { get; set; } = new List<SessionAttendance>();
}
