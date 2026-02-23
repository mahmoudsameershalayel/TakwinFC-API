using AutoMapper;
using MediatR;
using System.Net;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Queries.GetAllTeamsQuery;

public class GetAllTeamsHandler : IRequestHandler<GetAllTeamsQuery, ResponseResult<PagedResponse<TeamDto>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public GetAllTeamsHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<PagedResponse<TeamDto>>> Handle(GetAllTeamsQuery request, CancellationToken cancellationToken)
    {
        var pagedTeams = await _repositoryManager.Team.GetAllTeamsAsync(request.Parameters);
        var teamDtos = _mapper.Map<List<TeamDto>>(pagedTeams);

        var pagedResponse = new PagedResponse<TeamDto>
        {
            Items = teamDtos,
            MetaData = pagedTeams.MetaData
        };

        return ResponseResult<PagedResponse<TeamDto>>.Success(
            pagedResponse,
            _localizationService.GetLocalizedString("DataRetrievedSuccessfully"));
    }
}
