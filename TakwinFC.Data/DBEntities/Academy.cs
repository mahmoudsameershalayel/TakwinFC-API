using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.DBEntities;

namespace Takwin.Data.DBEntities;

public class Academy : AuditableEntity
{
    // Step 1: Basic Information
    public string Name { get; set; } = string.Empty;
    public int? FoundedYear { get; set; }
    public string? CommercialRegistration { get; set; }
    public string? TaxNumber { get; set; }

    // Step 2: Contact Information
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Phone { get; set; }
    public string? PhoneNumbers { get; set; } // JSON array
    public string? SocialMedia { get; set; } // JSON array of {platform, url}

    // Step 3: Location
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Address { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    // Step 4: Visual Identity
    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? PrimaryColor { get; set; }

    // Step 5: Description
    public string? About { get; set; }
    public string? Facilities { get; set; }
    public string? TrainingPhilosophy { get; set; }
    public string? Achievements { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Subscription? Subscription { get; set; }
    public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();
    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();
    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
    public virtual ICollection<Coach> Coaches { get; set; } = new List<Coach>();
    public virtual ICollection<FeePlan> FeePlans { get; set; } = new List<FeePlan>();
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    public virtual ICollection<SessionTemplate> SessionTemplates { get; set; } = new List<SessionTemplate>();
    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();
    public virtual ICollection<PlayerEvaluation> PlayerEvaluations { get; set; } = new List<PlayerEvaluation>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
