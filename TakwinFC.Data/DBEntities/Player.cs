using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;

namespace Takwin.Data.DBEntities;

public class Player : AuditableEntity
{
    public int AcademyId { get; set; }
    public string? UserId { get; set; }

    // Legacy fields (kept for backward compatibility)
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; } = true;

    // Personal Information
    public string? FirstNameArabic { get; set; }
    public string? LastNameArabic { get; set; }
    public string? FirstNameEnglish { get; set; }
    public string? LastNameEnglish { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? NationalId { get; set; }
    public string? PreferredLanguage { get; set; }

    // Contact Information
    public string? PlayerMobile { get; set; }
    public string? HomeAddress { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? District { get; set; }

    // Physical Profile
    public decimal? Height { get; set; }
    public decimal? Weight { get; set; }
    public BloodType? BloodType { get; set; }
    public ShirtSize? ShirtSize { get; set; }
    public ShoeSize? ShoeSize { get; set; }
    public string? PhotoUrl { get; set; }

    // Football Profile
    public Position? PrimaryPosition { get; set; }
    public Position? SecondaryPosition { get; set; }
    public PreferredFoot? PreferredFoot { get; set; }
    public string? PreviousClubs { get; set; }
    public DateTime? RegistrationDate { get; set; }
    public string? ContractUrl { get; set; }

    // Medical Information
    public string? Allergies { get; set; }
    public string? ChronicConditions { get; set; }
    public string? Medications { get; set; }
    public string? InjuriesHistory { get; set; }
    public string? MedicalCertificateUrl { get; set; }
    public DateTime? MedicalCertificateExpiryDate { get; set; }
    public string? DoctorNotes { get; set; }
    public string? InsuranceInformation { get; set; }

    // Academic Information
    public string? SchoolName { get; set; }
    public string? Grade { get; set; }
    public string? AcademicPerformanceNotes { get; set; }

    // Computed Properties
    public string FullName
    {
        get
        {
            if (PreferredLanguage == "ar" && !string.IsNullOrWhiteSpace(FirstNameArabic))
                return $"{FirstNameArabic} {LastNameArabic}";
            else if (!string.IsNullOrWhiteSpace(FirstNameEnglish))
                return $"{FirstNameEnglish} {LastNameEnglish}";
            else
                return $"{FirstName} {LastName}";
        }
    }

    public int? Age => DateOfBirth != default ? (int)((DateTime.UtcNow - DateOfBirth).TotalDays / 365.25) : null;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser? User { get; set; }
    public virtual ICollection<PlayerGuardian> Guardians { get; set; } = new List<PlayerGuardian>();
    public virtual ICollection<TeamPlayer> TeamPlayers { get; set; } = new List<TeamPlayer>();
    public virtual ICollection<SessionAttendance> SessionAttendances { get; set; } = new List<SessionAttendance>();
    public virtual ICollection<MatchSquad> MatchSquads { get; set; } = new List<MatchSquad>();
    public virtual ICollection<MatchEvent> MatchEvents { get; set; } = new List<MatchEvent>();
    public virtual ICollection<PlayerEvaluation> Evaluations { get; set; } = new List<PlayerEvaluation>();
    public virtual ICollection<DevelopmentPlan> DevelopmentPlans { get; set; } = new List<DevelopmentPlan>();
    public virtual ICollection<PlayerFee> PlayerFees { get; set; } = new List<PlayerFee>();
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
