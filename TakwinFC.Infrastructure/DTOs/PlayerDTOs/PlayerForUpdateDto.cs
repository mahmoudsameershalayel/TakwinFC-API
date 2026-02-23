using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object for updating an existing player.
    /// All fields are nullable to support partial updates.
    /// Only provided fields will be updated in the database.
    /// </summary>
    public class PlayerForUpdateDto
    {
        #region Personal Information
        /// <summary>
        /// Gets or sets the player's first name in Arabic.
        /// </summary>
        public string? FirstNameArabic { get; set; }

        /// <summary>
        /// Gets or sets the player's last name in Arabic.
        /// </summary>
        public string? LastNameArabic { get; set; }

        /// <summary>
        /// Gets or sets the player's first name in English.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters")]
        public string? FirstNameEnglish { get; set; }

        /// <summary>
        /// Gets or sets the player's last name in English.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters")]
        public string? LastNameEnglish { get; set; }

        /// <summary>
        /// Gets or sets the player's date of birth.
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the player's gender.
        /// Integer value representing the Gender enum (e.g., 0 = Male, 1 = Female).
        /// </summary>
        public int? Gender { get; set; }

        /// <summary>
        /// Gets or sets the player's nationality.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "Nationality cannot exceed 100 characters")]
        public string? Nationality { get; set; }

        /// <summary>
        /// Gets or sets the player's national identification number.
        /// Maximum length of 50 characters when provided.
        /// </summary>
        [StringLength(50, ErrorMessage = "National ID cannot exceed 50 characters")]
        public string? NationalId { get; set; }

        /// <summary>
        /// Gets or sets the player's preferred language.
        /// Maximum length of 10 characters when provided.
        /// </summary>
        [StringLength(10, ErrorMessage = "Preferred language cannot exceed 10 characters")]
        public string? PreferredLanguage { get; set; }
        #endregion

        #region Contact Information
        /// <summary>
        /// Gets or sets the player's mobile phone number.
        /// Maximum length of 20 characters when provided.
        /// </summary>
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PlayerMobile { get; set; }

        /// <summary>
        /// Gets or sets the player's home address.
        /// Maximum length of 500 characters when provided.
        /// </summary>
        [StringLength(500, ErrorMessage = "Home address cannot exceed 500 characters")]
        public string? HomeAddress { get; set; }

        /// <summary>
        /// Gets or sets the city where the player resides.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        public string? City { get; set; }

        /// <summary>
        /// Gets or sets the country where the player resides.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        public string? Country { get; set; }

        /// <summary>
        /// Gets or sets the district where the player resides.
        /// Maximum length of 100 characters when provided.
        /// </summary>
        [StringLength(100, ErrorMessage = "District cannot exceed 100 characters")]
        public string? District { get; set; }
        #endregion

        #region Physical Profile
        /// <summary>
        /// Gets or sets the player's height in centimeters.
        /// Must be between 50 and 250 cm when provided.
        /// </summary>
        [Range(50, 250, ErrorMessage = "Height must be between 50 and 250 cm")]
        public decimal? Height { get; set; }

        /// <summary>
        /// Gets or sets the player's weight in kilograms.
        /// Must be between 10 and 200 kg when provided.
        /// </summary>
        [Range(10, 200, ErrorMessage = "Weight must be between 10 and 200 kg")]
        public decimal? Weight { get; set; }

        /// <summary>
        /// Gets or sets the player's blood type.
        /// Integer value representing the BloodType enum.
        /// </summary>
        public int? BloodType { get; set; }

        /// <summary>
        /// Gets or sets the player's shirt size.
        /// Integer value representing the ShirtSize enum.
        /// </summary>
        public int? ShirtSize { get; set; }

        /// <summary>
        /// Gets or sets the player's shoe size.
        /// Integer value representing the ShoeSize enum.
        /// </summary>
        public int? ShoeSize { get; set; }

        /// <summary>
        /// Gets or sets the URL to the player's photo.
        /// </summary>
        [Url(ErrorMessage = "Invalid URL format")]
        public string? PhotoUrl { get; set; }
        #endregion

        #region Football Profile
        /// <summary>
        /// Gets or sets the player's primary playing position.
        /// Integer value representing the Position enum.
        /// </summary>
        public int? PrimaryPosition { get; set; }

        /// <summary>
        /// Gets or sets the player's secondary playing position.
        /// Integer value representing the Position enum.
        /// </summary>
        public int? SecondaryPosition { get; set; }

        /// <summary>
        /// Gets or sets the player's preferred foot.
        /// Integer value representing the PreferredFoot enum.
        /// </summary>
        public int? PreferredFoot { get; set; }

        /// <summary>
        /// Gets or sets the list of previous clubs the player has been associated with.
        /// </summary>
        public List<PreviousClubDto>? PreviousClubs { get; set; }

        /// <summary>
        /// Gets or sets the date when the player registered with the academy.
        /// </summary>
        public DateTime? RegistrationDate { get; set; }

        /// <summary>
        /// Gets or sets the URL to the player's contract document.
        /// </summary>
        [Url(ErrorMessage = "Invalid URL format")]
        public string? ContractUrl { get; set; }
        #endregion

        #region Medical Information
        /// <summary>
        /// Gets or sets the player's known allergies.
        /// Maximum length of 1000 characters when provided.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Allergies description cannot exceed 1000 characters")]
        public string? Allergies { get; set; }

        /// <summary>
        /// Gets or sets the player's chronic medical conditions.
        /// Maximum length of 1000 characters when provided.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Chronic conditions description cannot exceed 1000 characters")]
        public string? ChronicConditions { get; set; }

        /// <summary>
        /// Gets or sets the medications the player is currently taking.
        /// Maximum length of 1000 characters when provided.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Medications description cannot exceed 1000 characters")]
        public string? Medications { get; set; }

        /// <summary>
        /// Gets or sets the player's injury history.
        /// Maximum length of 2000 characters when provided.
        /// </summary>
        [StringLength(2000, ErrorMessage = "Injuries history cannot exceed 2000 characters")]
        public string? InjuriesHistory { get; set; }

        /// <summary>
        /// Gets or sets the URL to the player's medical certificate.
        /// </summary>
        [Url(ErrorMessage = "Invalid URL format")]
        public string? MedicalCertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the expiry date of the player's medical certificate.
        /// </summary>
        public DateTime? MedicalCertificateExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets notes from the player's doctor.
        /// Maximum length of 2000 characters when provided.
        /// </summary>
        [StringLength(2000, ErrorMessage = "Doctor notes cannot exceed 2000 characters")]
        public string? DoctorNotes { get; set; }

        /// <summary>
        /// Gets or sets the player's insurance information.
        /// Maximum length of 500 characters when provided.
        /// </summary>
        [StringLength(500, ErrorMessage = "Insurance information cannot exceed 500 characters")]
        public string? InsuranceInformation { get; set; }
        #endregion

        #region Academic Information
        /// <summary>
        /// Gets or sets the name of the school the player attends.
        /// Maximum length of 200 characters when provided.
        /// </summary>
        [StringLength(200, ErrorMessage = "School name cannot exceed 200 characters")]
        public string? SchoolName { get; set; }

        /// <summary>
        /// Gets or sets the player's current grade level.
        /// Maximum length of 50 characters when provided.
        /// </summary>
        [StringLength(50, ErrorMessage = "Grade cannot exceed 50 characters")]
        public string? Grade { get; set; }

        /// <summary>
        /// Gets or sets notes about the player's academic performance.
        /// Maximum length of 1000 characters when provided.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Academic performance notes cannot exceed 1000 characters")]
        public string? AcademicPerformanceNotes { get; set; }
        #endregion

        #region Status
        /// <summary>
        /// Gets or sets the player's current status (e.g., "active", "inactive").
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the player is active.
        /// </summary>
        public bool? IsActive { get; set; }
        #endregion
    }
}
