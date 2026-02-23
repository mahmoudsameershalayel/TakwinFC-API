using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetPlayerByIdQuery;

/// <summary>
/// Query to retrieve a single player by ID with complete details.
/// Includes guardians and documents in the response.
/// </summary>
public class GetPlayerByIdQuery : IRequest<ResponseResult<PlayerDto>>
{
    /// <summary>
    /// Gets or sets the player identifier.
    /// </summary>
    public int PlayerId { get; set; }
}
