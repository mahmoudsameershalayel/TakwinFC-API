using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetAllPlayersQuery;

/// <summary>
/// Query to retrieve all players with pagination and filtering.
/// </summary>
public class GetAllPlayersQuery : IRequest<ResponseResult<PagedResponse<PlayerDto>>>
{
    public int AcademyId { get; set; }
    /// <summary>
    /// Gets or sets the player parameters for pagination and filtering.
    /// Supports filtering by academy, branch, team, age range, gender, status, position, and search term.
    /// </summary>
    public PlayerParameters Parameters { get; set; } = new PlayerParameters();
}
