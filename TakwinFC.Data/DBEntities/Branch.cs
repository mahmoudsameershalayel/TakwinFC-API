using Takwin.Data.DBEntities.Common;
using TakwinFC.Data.DBEntities;

namespace Takwin.Data.DBEntities;

public class Branch : AuditableEntity
{
    public int AcademyId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }

    public int? MaxCapacity { get; set; }

    public string? City { get; set; }
    public string? Country { get; set; }
    public string? District { get; set; }

    public bool IsActive { get; set; } = true;

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    // Navigation
    public virtual Academy Academy { get; set; } = null!;
    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();
    public virtual ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();

    // Facilities (simple approach)
    public virtual ICollection<BranchFacility> Facilities { get; set; } = new List<BranchFacility>();
}
