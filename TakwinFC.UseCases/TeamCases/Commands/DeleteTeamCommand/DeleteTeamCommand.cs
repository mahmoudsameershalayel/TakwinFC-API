using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.TeamCases.Commands.DeleteTeamCommand;

public class DeleteTeamCommand : IRequest<ResponseResult<object>>
{
    public int TeamId { get; set; }
}
