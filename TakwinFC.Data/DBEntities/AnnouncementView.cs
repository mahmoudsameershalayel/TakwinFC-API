using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class AnnouncementView : BaseEntity
{
    public int AnnouncementId { get; set; }
    public string? UserId { get; set; }
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    public bool HasAcknowledged { get; set; }

    // Navigation properties
    public virtual Announcement Announcement { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;
}
