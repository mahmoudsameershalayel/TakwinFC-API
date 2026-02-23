namespace TakwinFC.Infrastructure.DTOs.TeamDTOs;

public class TeamDto
{
    public int Id { get; set; }
    public int AcademyId { get; set; }
    public int? BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? AgeCategory { get; set; }
    public string? Gender { get; set; }
    public string? Season { get; set; }
    public string Level { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int CurrentPlayers { get; set; }
    public string? Formation { get; set; }
    public string? KitColor { get; set; }
    public int? CoachId { get; set; }
    public string? CoachName { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public string? UpdatedAt { get; set; }
}
