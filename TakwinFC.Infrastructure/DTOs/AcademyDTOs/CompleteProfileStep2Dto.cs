using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.AcademyDTOs
{
    public class CompleteProfileStep2Dto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Url(ErrorMessage = "Invalid website URL")]
        public string? Website { get; set; }

        [Required(ErrorMessage = "At least one phone number is required")]
        [MinLength(1, ErrorMessage = "At least one phone number is required")]
        public List<string> PhoneNumbers { get; set; } = new List<string>();

        public List<SocialMediaDto>? SocialMedia { get; set; }
    }

    public class SocialMediaDto
    {
        [Required]
        public string Platform { get; set; } = string.Empty;

        [Required]
        [Url]
        public string Url { get; set; } = string.Empty;
    }

    public class CompleteProfileStep2ResponseDto
    {
        public int CurrentStep { get; set; }
        public int NextStep { get; set; }
    }
}
