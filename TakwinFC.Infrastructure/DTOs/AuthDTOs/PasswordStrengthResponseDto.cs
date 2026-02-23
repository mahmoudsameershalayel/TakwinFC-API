
namespace TakwinFC.Infrastructure.DTOs.AuthDTOs
{
    public class PasswordStrengthResponseDto
    {
        public string Strength { get; set; } = string.Empty;
        public int Score { get; set; }
        public List<string> Suggestions { get; set; } = new();
        public bool MeetsRequirements { get; set; }
    }
}
