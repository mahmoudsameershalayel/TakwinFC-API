using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object for player guardian information in responses.
    /// </summary>
    public class PlayerGuardianDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the guardian.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the full name of the guardian.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the relationship type between the guardian and player (e.g., "Father", "Mother", "Other").
        /// String representation of the RelationshipType enum.
        /// </summary>
        public string? RelationshipType { get; set; }

        /// <summary>
        /// Gets or sets the guardian's phone number.
        /// </summary>
        [Phone]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the guardian's email address.
        /// </summary>
        [EmailAddress]
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is the primary guardian.
        /// </summary>
        public bool IsPrimary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this guardian is an emergency contact.
        /// </summary>
        public bool IsEmergencyContact { get; set; }
    }
}
