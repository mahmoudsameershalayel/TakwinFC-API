using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.AcademyDTOs
{
    public class CompleteProfileStep3Dto
    {
        [Required(ErrorMessage = "Country is required")]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required")]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
    }

    public class CompleteProfileStep3ResponseDto
    {
        public int CurrentStep { get; set; }
        public int NextStep { get; set; }
    }
}
