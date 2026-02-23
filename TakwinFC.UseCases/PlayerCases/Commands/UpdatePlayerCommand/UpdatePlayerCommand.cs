using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;

namespace TakwinFC.UseCases.PlayerCases.Commands.UpdatePlayerCommand;

/// <summary>
/// Command to update an existing player's information.
/// Supports partial updates - only provided fields will be updated.
/// </summary>
public class UpdatePlayerCommand : IRequest<ResponseResult<PlayerDto>>
{
    /// <summary>
    /// Gets or sets the player identifier.
    /// </summary>
    public int PlayerId { get; set; }

    /// <summary>
    /// Gets or sets the player data transfer object containing fields to update.
    /// </summary>
    public PlayerForUpdateDto Dto { get; set; } = null!;
}
