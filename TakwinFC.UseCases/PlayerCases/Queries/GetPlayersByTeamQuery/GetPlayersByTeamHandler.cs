using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetPlayersByTeamQuery;

/// <summary>
/// Handler for retrieving all players belonging to a specific team.
/// </summary>
public class GetPlayersByTeamHandler : IRequestHandler<GetPlayersByTeamQuery, ResponseResult<PagedResponse<PlayerDto>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public GetPlayersByTeamHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<PagedResponse<PlayerDto>>> Handle(GetPlayersByTeamQuery request, CancellationToken cancellationToken)
    {
        // Validate team exists
        var team = await _repositoryManager.Team.GetTeamByIdAsync(request.AcademyId , request.TeamId);
        if (team == null)
        {
            return ResponseResult<PagedResponse<PlayerDto>>.NotFound(
                _localizationService.GetLocalizedString("TeamNotFound"));
        }

        // Override TeamId in parameters to ensure consistency
        request.Parameters.TeamId = request.TeamId;

        // Get paginated players for the team
        var pagedPlayers = await _repositoryManager.Player.GetAllPlayersAsync(request.AcademyId , request.Parameters);
        var playerDtos = _mapper.Map<List<PlayerDto>>(pagedPlayers);

        var pagedResponse = new PagedResponse<PlayerDto>
        {
            Items = playerDtos,
            MetaData = pagedPlayers.MetaData
        };

        return ResponseResult<PagedResponse<PlayerDto>>.Success(
            pagedResponse,
            _localizationService.GetLocalizedString("DataRetrievedSuccessfully"));
    }
}
