using System.ComponentModel.DataAnnotations;

namespace TakwinFC.Infrastructure.DTOs.PlayerDTOs
{
    /// <summary>
    /// Data transfer object for player document information in responses.
    /// </summary>
    public class PlayerDocumentDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the document.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        [Required]
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the file path or URL where the document is stored.
        /// </summary>
        public string? FilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of document (e.g., "Contract", "MedicalCertificate", "BirthCertificate").
        /// String representation of the DocumentType enum.
        /// </summary>
        public string? DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the document was uploaded.
        /// </summary>
        public DateTime UploadedAt { get; set; }

        /// <summary>
        /// Gets or sets the full name of the person who uploaded the document.
        /// </summary>
        public string? UploadedBy { get; set; }
    }
}
