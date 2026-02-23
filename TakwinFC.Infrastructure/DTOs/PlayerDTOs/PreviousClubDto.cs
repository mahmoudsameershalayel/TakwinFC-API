using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object representing a player's previous club history.
    /// Used to structure the PreviousClubs JSON field.
    /// </summary>
    public class PreviousClubDto
    {
        /// <summary>
        /// Gets or sets the name of the previous club.
        /// </summary>
        [Required]
        public string ClubName { get; set; }

        /// <summary>
        /// Gets or sets the year the player joined the club.
        /// </summary>
        public int? YearFrom { get; set; }

        /// <summary>
        /// Gets or sets the year the player left the club.
        /// </summary>
        public int? YearTo { get; set; }
    }
}
