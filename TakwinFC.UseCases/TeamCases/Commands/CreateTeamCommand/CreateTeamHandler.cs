using AutoMapper;
using MediatR;
using System.Net;
using Takwin.Data.DBEntities;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.CreateTeamCommand;

public class CreateTeamHandler : IRequestHandler<CreateTeamCommand, ResponseResult<TeamDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public CreateTeamHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<TeamDto>> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        // Validate branch exists and belongs to academy
        var branch = await _repositoryManager.Branch.GetBranchById(request.Dto.BranchId);
        if (branch == null)
        {
            return ResponseResult<TeamDto>.BadRequest(
                _localizationService.GetLocalizedString("BranchNotFound")
               );
        }

        if (branch.AcademyId != request.AcademyId)
        {
            return ResponseResult<TeamDto>.BadRequest(
                _localizationService.GetLocalizedString("BranchDoesNotBelongToAcademy")
             );
        }

        // Check team name uniqueness within branch
        var isUnique = await _repositoryManager.Team.IsTeamNameUniqueAsync(
            request.AcademyId,
            request.Dto.BranchId,
            request.Dto.Name,
            null);

        if (!isUnique)
        {
            return ResponseResult<TeamDto>.BadRequest(
                _localizationService.GetLocalizedString("TeamNameMustBeUnique"));
        }

        // If CoachId provided, verify coach exists and belongs to academy
        if (request.Dto.CoachId.HasValue)
        {
            var coach = await _repositoryManager.Coach.GetCoachById(request.Dto.CoachId.Value);
            if (coach == null)
            {
                return ResponseResult<TeamDto>.NotFound(
                    _localizationService.GetLocalizedString("CoachNotFound"));
            }

            if (coach.AcademyId != request.AcademyId)
            {
                return ResponseResult<TeamDto>.BadRequest(
                    _localizationService.GetLocalizedString("CoachDoesNotBelongToAcademy"));
            }

            if (!coach.IsActive)
            {
                return ResponseResult<TeamDto>.BadRequest(
                    _localizationService.GetLocalizedString("CoachIsNotActive"));
            }
        }

        // Map DTO to Team entity
        var team = _mapper.Map<Team>(request.Dto);
        team.AcademyId = request.AcademyId;
        team.CurrentPlayers = 0;
        team.Status = "active";
        team.CreatedAt = DateTime.UtcNow;

        // Create team
        _repositoryManager.Team.CreateTeam(team);
        await _repositoryManager.SaveAsync();

        // Reload team with details for response
        var createdTeam = await _repositoryManager.Team.GetTeamByIdWithDetailsAsync(team.Id);
        var teamDto = _mapper.Map<TeamDto>(createdTeam);

        return ResponseResult<TeamDto>.Success(
            teamDto,
            _localizationService.GetLocalizedString("TeamCreatedSuccessfully"));
    }
}
