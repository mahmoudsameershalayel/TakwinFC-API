using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.TeamCases.Commands.UpdateTeamCommand;

public class UpdateTeamCommand : IRequest<ResponseResult<TeamDto>>
{
    public int TeamId { get; set; }
    public TeamForUpdateDto Dto { get; set; } = null!;
}
