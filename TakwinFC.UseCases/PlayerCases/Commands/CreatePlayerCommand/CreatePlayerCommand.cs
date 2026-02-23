using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.PlayerCases.Commands.CreatePlayerCommand;

/// <summary>
/// Command to create a new player in the academy.
/// </summary>
public class CreatePlayerCommand : IRequest<ResponseResult<PlayerDto>>
{
    /// <summary>
    /// Gets or sets the academy identifier.
    /// </summary>
    public int AcademyId { get; set; }

    /// <summary>
    /// Gets or sets the player data transfer object containing all registration information.
    /// </summary>
    public PlayerForCreateDto Dto { get; set; } = null!;
}
