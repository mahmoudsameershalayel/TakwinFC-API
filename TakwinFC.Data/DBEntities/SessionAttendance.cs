using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class SessionAttendance : AuditableEntity
{
    public int SessionId { get; set; }
    public int PlayerId { get; set; }
    public string? Status { get; set; }
    public string? AbsenceReason { get; set; }
    public string? CoachNotes { get; set; }

    // Navigation properties
    public virtual TrainingSession Session { get; set; } = null!;
    public virtual Player Player { get; set; } = null!;
}
