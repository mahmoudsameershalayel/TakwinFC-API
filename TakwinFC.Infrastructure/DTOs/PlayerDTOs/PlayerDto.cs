namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object for complete player information in responses.
    /// Includes all personal, contact, physical, football, medical, and academic data.
    /// </summary>
    public class PlayerDto
    {
        #region Personal Information
        /// <summary>
        /// Gets or sets the unique identifier for the player.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the academy identifier.
        /// </summary>
        public int AcademyId { get; set; }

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
        /// </summary>
        public string? FirstNameEnglish { get; set; }

        /// <summary>
        /// Gets or sets the player's last name in English.
        /// </summary>
        public string? LastNameEnglish { get; set; }

        /// <summary>
        /// Gets or sets the player's full name, computed based on preferred language.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the player's date of birth.
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the player's age, calculated from date of birth.
        /// </summary>
        public int? Age { get; set; }

        /// <summary>
        /// Gets or sets the player's gender (e.g., "Male", "Female").
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Gets or sets the player's nationality.
        /// </summary>
        public string? Nationality { get; set; }

        /// <summary>
        /// Gets or sets the player's national identification number.
        /// </summary>
        public string? NationalId { get; set; }

        /// <summary>
        /// Gets or sets the player's preferred language (e.g., "en", "ar").
        /// </summary>
        public string? PreferredLanguage { get; set; }
        #endregion

        #region Contact Information
        /// <summary>
        /// Gets or sets the player's mobile phone number.
        /// </summary>
        public string? PlayerMobile { get; set; }

        /// <summary>
        /// Gets or sets the player's home address.
        /// </summary>
        public string? HomeAddress { get; set; }

        /// <summary>
        /// Gets or sets the city where the player resides.
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Gets or sets the country where the player resides.
        /// </summary>
        public string? Country { get; set; }

        /// <summary>
        /// Gets or sets the district where the player resides.
        /// </summary>
        public string? District { get; set; }
        #endregion

        #region Physical Profile
        /// <summary>
        /// Gets or sets the player's height in centimeters.
        /// </summary>
        public decimal? Height { get; set; }

        /// <summary>
        /// Gets or sets the player's weight in kilograms.
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// Gets or sets the player's blood type (e.g., "APositive", "ONegative").
        /// </summary>
        public string? BloodType { get; set; }

        /// <summary>
        /// Gets or sets the player's shirt size (e.g., "Small", "Medium", "Large").
        /// </summary>
        public string? ShirtSize { get; set; }

        /// <summary>
        /// Gets or sets the player's shoe size.
        /// </summary>
        public int? ShoeSize { get; set; }

        /// <summary>
        /// Gets or sets the URL to the player's photo.
        /// </summary>
        public string? PhotoUrl { get; set; }
        #endregion

        #region Football Profile
        /// <summary>
        /// Gets or sets the player's primary playing position (e.g., "Goalkeeper", "Striker").
        /// </summary>
        public string? PrimaryPosition { get; set; }

        /// <summary>
        /// Gets or sets the player's secondary playing position.
        /// </summary>
        public string? SecondaryPosition { get; set; }

        /// <summary>
        /// Gets or sets the player's preferred foot (e.g., "Right", "Left", "Both").
        /// </summary>
        public string? PreferredFoot { get; set; }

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
        public string? ContractUrl { get; set; }
        #endregion

        #region Medical Information
        /// <summary>
        /// Gets or sets the player's known allergies.
        /// </summary>
        public string? Allergies { get; set; }

        /// <summary>
        /// Gets or sets the player's chronic medical conditions.
        /// </summary>
        public string? ChronicConditions { get; set; }

        /// <summary>
        /// Gets or sets the medications the player is currently taking.
        /// </summary>
        public string? Medications { get; set; }

        /// <summary>
        /// Gets or sets the player's injury history.
        /// </summary>
        public string? InjuriesHistory { get; set; }

        /// <summary>
        /// Gets or sets the URL to the player's medical certificate.
        /// </summary>
        public string? MedicalCertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the expiry date of the player's medical certificate.
        /// </summary>
        public DateTime? MedicalCertificateExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets notes from the player's doctor.
        /// </summary>
        public string? DoctorNotes { get; set; }

        /// <summary>
        /// Gets or sets the player's insurance information.
        /// </summary>
        public string? InsuranceInformation { get; set; }
        #endregion

        #region Academic Information
        /// <summary>
        /// Gets or sets the name of the school the player attends.
        /// </summary>
        public string? SchoolName { get; set; }

        /// <summary>
        /// Gets or sets the player's current grade level.
        /// </summary>
        public string? Grade { get; set; }

        /// <summary>
        /// Gets or sets notes about the player's academic performance.
        /// </summary>
        public string? AcademicPerformanceNotes { get; set; }
        #endregion

        #region Related Data
        /// <summary>
        /// Gets or sets the list of guardians associated with the player.
        /// </summary>
        public List<PlayerGuardianDto> Guardians { get; set; } = new List<PlayerGuardianDto>();

        /// <summary>
        /// Gets or sets the list of documents associated with the player.
        /// </summary>
        public List<PlayerDocumentDto> Documents { get; set; } = new List<PlayerDocumentDto>();

        /// <summary>
        /// Gets or sets the player's current status (e.g., "active", "inactive").
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the player is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the player record was created (ISO 8601 format).
        /// </summary>
        public string CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the player record was last updated (ISO 8601 format).
        /// </summary>
        public string? UpdatedAt { get; set; }
        #endregion
    }
}
