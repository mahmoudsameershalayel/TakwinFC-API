using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.AcademyDTOs
{
    public class CompleteProfileStep1Dto
    {
        [Required(ErrorMessage = "Academy name is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Academy name must be between 3 and 200 characters")]
        public string AcademyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Founded year is required")]
        [Range(1900, 2100, ErrorMessage = "Founded year must be a valid year")]
        public int FoundedYear { get; set; }

        [StringLength(100)]
        public string? CommercialRegistration { get; set; }

        [StringLength(100)]
        public string? TaxNumber { get; set; }
    }

    public class CompleteProfileStep1ResponseDto
    {
        public int CurrentStep { get; set; }
        public int NextStep { get; set; }
    }
}
