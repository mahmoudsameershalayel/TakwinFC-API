using Takwin.Data.DBEntities.Common;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;

namespace Takwin.Data.DBEntities;

public class Document : BaseEntity
{
    public int AcademyId { get; set; }
    public string? UploadedById { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public string? DocumentType { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // New fields for player-specific documents
    public int? PlayerId { get; set; }
    public DocumentType? DocumentTypeEnum { get; set; }

    // Navigation properties
    public virtual Academy Academy { get; set; } = null!;
    public virtual ApplicationUser UploadedBy { get; set; } = null!;
    public virtual Player? Player { get; set; }
}
