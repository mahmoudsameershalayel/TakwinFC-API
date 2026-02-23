using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.TeamCases.Queries.GetTeamsByBranchQuery;

public class GetTeamsByBranchQuery : IRequest<ResponseResult<List<TeamDto>>>
{
    public int BranchId { get; set; }
}
