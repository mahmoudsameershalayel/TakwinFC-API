using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class Announcement : AuditableEntity
{
    public int AcademyId { get; set; }
    public string? CreatedById { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Priority { get; set; }
    public string? Status { get; set; }
    public DateTime? PublishDate { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser CreatedByUser { get; set; } = null!;
    public virtual ICollection<AnnouncementView> Views { get; set; } = new List<AnnouncementView>();
}
