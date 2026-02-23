using MediatR;
using Microsoft.AspNetCore.Http;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerDocumentCommand;

/// <summary>
/// Command to upload a document for a player.
/// </summary>
public class UploadPlayerDocumentCommand : IRequest<ResponseResult<PlayerDocumentDto>>
{
    /// <summary>
    /// Gets or sets the player identifier.
    /// </summary>
    public int PlayerId { get; set; }

    /// <summary>
    /// Gets or sets the document type (e.g., 0 = Contract, 1 = MedicalCertificate, 2 = BirthCertificate).
    /// Integer value representing the DocumentType enum.
    /// </summary>
    public int DocumentType { get; set; }

    /// <summary>
    /// Gets or sets the document file to upload.
    /// </summary>
    public IFormFile File { get; set; } = null!;

    /// <summary>
    /// Gets or sets the user ID of the person uploading the document.
    /// </summary>
    public int UploadedByUserId { get; set; }
}
