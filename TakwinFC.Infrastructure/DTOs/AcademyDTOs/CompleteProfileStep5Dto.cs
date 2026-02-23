using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.AcademyDTOs
{
    public class CompleteProfileStep5Dto
    {
        [Required(ErrorMessage = "About section is required")]
        [StringLength(2000, ErrorMessage = "About section cannot exceed 2000 characters")]
        public string About { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Facilities { get; set; }

        [StringLength(2000)]
        public string? TrainingPhilosophy { get; set; }

        [StringLength(2000)]
        public string? Achievements { get; set; }
    }

    public class CompleteProfileStep5ResponseDto
    {
        public bool ProfileCompleted { get; set; }
        public int AcademyId { get; set; }
    }
}
