using Microsoft.AspNetCore.Identity;
using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities.Identity;

public class ApplicationUser : IdentityUser
{
    public int? AcademyId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public string? PasswordHistory { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public bool IsActive { get; set; } = true;
    public bool NeedsProfileCompletion { get; set; } = false;
    public int ProfileCompletionStep { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    // Navigation properties
    public virtual Academy? Academy { get; set; }
    public virtual Player? Player { get; set; }
    public virtual Coach? Coach { get; set; }
    public virtual ICollection<PlayerGuardian> GuardianOf { get; set; } = new List<PlayerGuardian>();
    public virtual ICollection<PlayerEvaluation> EvaluationsGiven { get; set; } = new List<PlayerEvaluation>();
    public virtual ICollection<Payment> PaymentsRecorded { get; set; } = new List<Payment>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<Announcement> AnnouncementsCreated { get; set; } = new List<Announcement>();
    public virtual ICollection<AnnouncementView> AnnouncementViews { get; set; } = new List<AnnouncementView>();
    public virtual ICollection<Message> MessagesSent { get; set; } = new List<Message>();
    public virtual ICollection<Message> MessagesReceived { get; set; } = new List<Message>();
    public virtual ICollection<Document> DocumentsUploaded { get; set; } = new List<Document>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
