using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.AcademyDTOs
{
    public class CompleteProfileStep4Dto
    {
        public IFormFile? Logo { get; set; }

        public IFormFile? CoverImage { get; set; }

        [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Invalid color format. Use hex format like #0fbd3b")]
        public string? PrimaryColor { get; set; }
    }

    public class CompleteProfileStep4ResponseDto
    {
        public int CurrentStep { get; set; }
        public int NextStep { get; set; }
        public string? LogoUrl { get; set; }
        public string? CoverImageUrl { get; set; }
    }
}
