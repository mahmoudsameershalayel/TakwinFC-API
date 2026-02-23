using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetPlayersByTeamQuery;

/// <summary>
/// Query to retrieve all players belonging to a specific team.
/// Supports pagination and filtering.
/// </summary>
public class GetPlayersByTeamQuery : IRequest<ResponseResult<PagedResponse<PlayerDto>>>
{
    public int AcademyId { get; set; }
    /// <summary>
    /// Gets or sets the team identifier.
    /// </summary>
    public int TeamId { get; set; }

    /// <summary>
    /// Gets or sets the player parameters for pagination and filtering.
    /// The TeamId in parameters will be overridden by the TeamId property.
    /// </summary>
    public PlayerParameters Parameters { get; set; } = new PlayerParameters();
}
