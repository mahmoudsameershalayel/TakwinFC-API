using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;

namespace Takwin.Data.DBEntities;

public class PlayerGuardian : AuditableEntity
{
    public int PlayerId { get; set; }
    public string? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Relationship { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrimary { get; set; }

    // New fields
    public string? Email { get; set; }
    public bool IsEmergencyContact { get; set; }
    public RelationshipType? RelationshipType { get; set; }

    // Navigation properties
    public virtual Player Player { get; set; } = null!;
    public virtual ApplicationUser? User { get; set; }
}
