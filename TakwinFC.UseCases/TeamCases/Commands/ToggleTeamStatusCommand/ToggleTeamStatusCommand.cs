using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.TeamCases.Commands.ToggleTeamStatusCommand;

public class ToggleTeamStatusCommand : IRequest<ResponseResult<TeamDto>>
{
    public int TeamId { get; set; }
}
