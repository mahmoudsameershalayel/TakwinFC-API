using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;

namespace Takwin.Data.DBEntities;

public class Message : AuditableEntity
{
    public int AcademyId { get; set; }
    public string? SenderId { get; set; }
    public string? RecipientId { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public bool IsRead { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser Sender { get; set; } = null!;
    public virtual ApplicationUser Recipient { get; set; } = null!;
}
