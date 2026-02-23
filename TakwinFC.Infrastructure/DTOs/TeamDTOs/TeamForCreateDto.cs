namespace TakwinFC.Infrastructure.DTOs.TeamDTOs;

public class TeamForCreateDto
{
    public string Name { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string Season { get; set; } = string.Empty;
    public string AgeCategory { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public string Formation { get; set; } = string.Empty;
    public string KitColor { get; set; } = string.Empty;
    public int? CoachId { get; set; }
    public string? ImageUrl { get; set; }
}
