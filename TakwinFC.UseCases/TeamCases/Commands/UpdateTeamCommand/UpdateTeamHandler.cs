using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.UpdateTeamCommand;

public class UpdateTeamHandler : IRequestHandler<UpdateTeamCommand, ResponseResult<TeamDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public UpdateTeamHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<TeamDto>> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
    {
        var team = await _repositoryManager.Team.GetTeamByIdWithDetailsAsync(request.TeamId);
        if (team == null)
            return ResponseResult<TeamDto>.NotFound(_localizationService.GetLocalizedString("TeamNotFound"));

        // If Name changed, check uniqueness within branch
        if (!string.IsNullOrWhiteSpace(request.Dto.Name) && request.Dto.Name != team.Name)
        {
            var isUnique = await _repositoryManager.Team.IsTeamNameUniqueAsync(
                team.AcademyId,
                team.BranchId,
                request.Dto.Name,
                team.Id);

            if (!isUnique)
                return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("TeamNameMustBeUnique"));
        }

        // If MaxCapacity changed, validate >= CurrentPlayers
        if (request.Dto.MaxCapacity.HasValue && request.Dto.MaxCapacity.Value < team.CurrentPlayers)
            return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("CannotReduceCapacityBelowCurrentPlayers"));

        // If BranchId changed, validate no active players
        if (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value != team.BranchId && team.CurrentPlayers > 0)
            return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("CannotChangeBranchWithActivePlayers"));

        // If BranchId changed, validate branch exists + belongs to academy
        if (request.Dto.BranchId.HasValue && request.Dto.BranchId.Value != team.BranchId)
        {
            var branch = await _repositoryManager.Branch.GetBranchById(request.Dto.BranchId.Value);
            if (branch == null)
                return ResponseResult<TeamDto>.NotFound(_localizationService.GetLocalizedString("BranchNotFound"));

            if (branch.AcademyId != team.AcademyId)
                return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("BranchDoesNotBelongToAcademy"));
        }

        // If CoachId changed, verify new coach exists + belongs + active
        if (request.Dto.CoachId.HasValue && request.Dto.CoachId.Value != team.CoachId)
        {
            var coach = await _repositoryManager.Coach.GetCoachById(request.Dto.CoachId.Value);
            if (coach == null)
                return ResponseResult<TeamDto>.NotFound(_localizationService.GetLocalizedString("CoachNotFound"));

            if (coach.AcademyId != team.AcademyId)
                return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("CoachDoesNotBelongToAcademy"));

            if (!coach.IsActive)
                return ResponseResult<TeamDto>.BadRequest(_localizationService.GetLocalizedString("CoachIsNotActive"));
        }

        // Apply partial updates
        if (!string.IsNullOrWhiteSpace(request.Dto.Name))
            team.Name = request.Dto.Name;

        if (request.Dto.BranchId.HasValue)
            team.BranchId = request.Dto.BranchId.Value;

        if (!string.IsNullOrWhiteSpace(request.Dto.Season))
            team.Season = request.Dto.Season;

        if (!string.IsNullOrWhiteSpace(request.Dto.AgeCategory))
            team.AgeCategory = request.Dto.AgeCategory;

        if (!string.IsNullOrWhiteSpace(request.Dto.Level))
            team.Level = request.Dto.Level;

        if (!string.IsNullOrWhiteSpace(request.Dto.Gender))
            team.Gender = request.Dto.Gender;

        if (request.Dto.MaxCapacity.HasValue)
            team.MaxCapacity = request.Dto.MaxCapacity.Value;

        if (!string.IsNullOrWhiteSpace(request.Dto.Formation))
            team.Formation = request.Dto.Formation;

        if (!string.IsNullOrWhiteSpace(request.Dto.KitColor))
            team.KitColor = request.Dto.KitColor;

        if (request.Dto.CoachId.HasValue)
            team.CoachId = request.Dto.CoachId.Value;

        if (request.Dto.ImageUrl != null)
            team.ImageUrl = request.Dto.ImageUrl;

        team.UpdatedAt = DateTime.UtcNow;

        _repositoryManager.Team.UpdateTeam(team);
        await _repositoryManager.SaveAsync();

        var updatedTeam = await _repositoryManager.Team.GetTeamByIdWithDetailsAsync(team.Id);
        var teamDto = _mapper.Map<TeamDto>(updatedTeam);

        return ResponseResult<TeamDto>.Success(
            teamDto,
            _localizationService.GetLocalizedString("TeamUpdatedSuccessfully"));
    }
}
