using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object for creating a new player guardian.
    /// Used when registering a player with guardian information.
    /// </summary>
    public class PlayerGuardianForCreateDto
    {
        /// <summary>
        /// Gets or sets the full name of the guardian.
        /// Required field with maximum length of 100 characters.
        /// </summary>
        [Required(ErrorMessage = "Guardian full name is required")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the relationship type between the guardian and player.
        /// Integer value representing the RelationshipType enum (e.g., 0 = Father, 1 = Mother, 2 = Other).
        /// </summary>
        [Required(ErrorMessage = "Relationship type is required")]
        public int RelationshipType { get; set; }

        /// <summary>
        /// Gets or sets the guardian's phone number.
        /// Required field with maximum length of 20 characters.
        /// </summary>
        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the guardian's email address.
        /// Optional field with maximum length of 100 characters.
        /// </summary>
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is the primary guardian.
        /// Defaults to false.
        /// </summary>
        public bool IsPrimary { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether this guardian is an emergency contact.
        /// Defaults to false.
        /// </summary>
        public bool IsEmergencyContact { get; set; } = false;
    }
}
