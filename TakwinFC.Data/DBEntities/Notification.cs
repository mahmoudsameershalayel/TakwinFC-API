using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class Notification : BaseEntity
{
    public int AcademyId { get; set; }
    public string? UserId { get; set; }
    public string? Type { get; set; }
    public string? Title { get; set; }
    public string? Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;
}
