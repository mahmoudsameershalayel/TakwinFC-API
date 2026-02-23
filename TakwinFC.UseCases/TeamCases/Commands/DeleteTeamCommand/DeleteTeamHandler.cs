using MediatR;
using System.Net;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.DeleteTeamCommand;

public class DeleteTeamHandler : IRequestHandler<DeleteTeamCommand, ResponseResult<object>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly LocalizationService _localizationService;

    public DeleteTeamHandler(
        IRepositoryManager repositoryManager,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<object>> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
    {
        var team = await _repositoryManager.Team.GetTeamByIdWithDetailsAsync(request.TeamId);
        if (team == null)
            return ResponseResult<object>.NotFound(_localizationService.GetLocalizedString("TeamNotFound"));

        if (team.CurrentPlayers > 0)
            return ResponseResult<object>.BadRequest(_localizationService.GetLocalizedString("CannotDeleteTeamWithPlayers"));

        _repositoryManager.Team.DeleteTeam(team);
        await _repositoryManager.SaveAsync();

        return ResponseResult<object>.Success(_localizationService.GetLocalizedString("TeamDeletedSuccessfully"));
    }
}
