using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.TeamCases.Queries.GetAllTeamsQuery;

public class GetAllTeamsQuery : IRequest<ResponseResult<PagedResponse<TeamDto>>>
{
    public TeamParameters Parameters { get; set; } = null!;
}
