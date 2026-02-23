using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetAllPlayersQuery;

/// <summary>
/// Handler for retrieving all players with pagination and filtering.
/// </summary>
public class GetAllPlayersHandler : IRequestHandler<GetAllPlayersQuery, ResponseResult<PagedResponse<PlayerDto>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public GetAllPlayersHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<PagedResponse<PlayerDto>>> Handle(GetAllPlayersQuery request, CancellationToken cancellationToken)
    {
        // Validate academy exists if specified
        if (request.Parameters.AcademyId.HasValue)
        {
            var academy = await _repositoryManager.Academy.GetAcademyById(request.Parameters.AcademyId.Value);
            if (academy == null)
            {
                return ResponseResult<PagedResponse<PlayerDto>>.NotFound(
                    _localizationService.GetLocalizedString("AcademyNotFound"));
            }
        }

        // Validate branch exists if specified
        if (request.Parameters.BranchId.HasValue)
        {
            var branch = await _repositoryManager.Branch.GetBranchById(request.Parameters.BranchId.Value);
            if (branch == null)
            {
                return ResponseResult<PagedResponse<PlayerDto>>.NotFound(
                    _localizationService.GetLocalizedString("BranchNotFound"));
            }
        }

        // Validate team exists if specified
        if (request.Parameters.TeamId.HasValue)
        {
            var team = await _repositoryManager.Team.GetTeamByIdAsync(request.AcademyId , request.Parameters.TeamId.Value);
            if (team == null)
            {
                return ResponseResult<PagedResponse<PlayerDto>>.NotFound(
                    _localizationService.GetLocalizedString("TeamNotFound"));
            }
        }

        // Get paginated and filtered players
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
