using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.TeamCases.Commands.CreateTeamCommand;

public class CreateTeamCommand : IRequest<ResponseResult<TeamDto>>
{
    public int AcademyId { get; set; }
    public TeamForCreateDto Dto { get; set; } = null!;
}
