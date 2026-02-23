using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Queries.GetTeamsByBranchQuery;

public class GetTeamsByBranchHandler
    : IRequestHandler<GetTeamsByBranchQuery, ResponseResult<List<TeamDto>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public GetTeamsByBranchHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<List<TeamDto>>> Handle(
        GetTeamsByBranchQuery request,
        CancellationToken cancellationToken)
    {
        // Verify branch exists
        var branchExists = await _repositoryManager.Branch.BranchExists(request.BranchId);
        if (!branchExists)
            return ResponseResult<List<TeamDto>>.NotFound(
                _localizationService.GetLocalizedString("BranchNotFound"));

        // Get teams by branch
        var teams = await _repositoryManager.Team.GetTeamsByBranchIdAsync(request.BranchId);
        var teamDtos = _mapper.Map<List<TeamDto>>(teams);

        return ResponseResult<List<TeamDto>>.Success(
            teamDtos,
            _localizationService.GetLocalizedString("DataRetrievedSuccessfully"));
    }
}
