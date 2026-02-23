using MediatR;
using Microsoft.AspNetCore.Http;
using TakwinFC.Infrastructure.DomainEntities;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerPhotoCommand;

/// <summary>
/// Command to upload a player's photo.
/// </summary>
public class UploadPlayerPhotoCommand : IRequest<ResponseResult<string>>
{
    /// <summary>
    /// Gets or sets the player identifier.
    /// </summary>
    public int PlayerId { get; set; }

    /// <summary>
    /// Gets or sets the photo file to upload.
    /// </summary>
    public IFormFile Photo { get; set; } = null!;
}
