using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Queries.GetPlayerByIdQuery;

/// <summary>
/// Handler for retrieving a single player by ID with complete details.
/// </summary>
public class GetPlayerByIdHandler : IRequestHandler<GetPlayerByIdQuery, ResponseResult<PlayerDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public GetPlayerByIdHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<PlayerDto>> Handle(GetPlayerByIdQuery request, CancellationToken cancellationToken)
    {
        var player = await _repositoryManager.Player.GetPlayerByIdWithDetailsAsync(request.PlayerId);
        if (player == null)
            return ResponseResult<PlayerDto>.NotFound(_localizationService.GetLocalizedString("PlayerNotFound"));

        var playerDto = _mapper.Map<PlayerDto>(player);

        return ResponseResult<PlayerDto>.Success(
            playerDto,
            _localizationService.GetLocalizedString("DataRetrievedSuccessfully"));
    }
}
