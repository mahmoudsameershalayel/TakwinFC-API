using Takwin.Data.DBEntities.Common;

namespace Takwin.Data.DBEntities;

public class Team : AuditableEntity
{
    public int AcademyId { get; set; }
    public int? BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AgeCategory { get; set; }
    public string? Gender { get; set; }
    public string? Season { get; set; }

    public string Level { get; set; } = string.Empty; // beginner, intermediate, advanced
    public int MaxCapacity { get; set; } // 10-30
    public int CurrentPlayers { get; set; } = 0; // Calculated field
    public string? Formation { get; set; }
    public string? KitColor { get; set; } // hex format #RRGGBB
    public int? CoachId { get; set; } // Single coach reference
    public string Status { get; set; } = "active"; // active, inactive
    public string? ImageUrl { get; set; }

    [Obsolete("Use Status property instead")]
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual Branch? Branch { get; set; }
    public virtual Coach? Coach { get; set; }
    public virtual ICollection<TeamPlayer> TeamPlayers { get; set; } = new List<TeamPlayer>();
    public virtual ICollection<TeamCoach> TeamCoaches { get; set; } = new List<TeamCoach>();
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();
}
