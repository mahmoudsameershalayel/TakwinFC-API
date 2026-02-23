using MediatR;
using TakwinFC.Infrastructure.DomainEntities;

namespace TakwinFC.UseCases.PlayerCases.Commands.DeletePlayerCommand;

/// <summary>
/// Command to delete a player from the academy.
/// Player can only be deleted if they have no active team associations.
/// </summary>
public class DeletePlayerCommand : IRequest<ResponseResult<object>>
{
    /// <summary>
    /// Gets or sets the player identifier.
    /// </summary>
    public int PlayerId { get; set; }
}
