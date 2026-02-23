using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.ToggleTeamStatusCommand;

public class ToggleTeamStatusHandler : IRequestHandler<ToggleTeamStatusCommand, ResponseResult<TeamDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public ToggleTeamStatusHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<TeamDto>> Handle(ToggleTeamStatusCommand request, CancellationToken cancellationToken)
    {
        var team = await _repositoryManager.Team.GetTeamByIdWithDetailsAsync(request.TeamId);
        if (team == null)
            return ResponseResult<TeamDto>.NotFound(_localizationService.GetLocalizedString("TeamNotFound"));

        // Toggle Status
        team.Status = team.Status == "active" ? "inactive" : "active";
        team.UpdatedAt = DateTime.UtcNow;

        _repositoryManager.Team.UpdateTeam(team);
        await _repositoryManager.SaveAsync();

        var teamDto = _mapper.Map<TeamDto>(team);

        return ResponseResult<TeamDto>.Success(
            teamDto,
            _localizationService.GetLocalizedString("TeamStatusUpdatedSuccessfully"));
    }
}
