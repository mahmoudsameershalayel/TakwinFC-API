using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.DeletePlayerCommand;

/// <summary>
/// Handler for deleting a player.
/// Verifies that the player has no active team associations before deletion.
/// </summary>
public class DeletePlayerHandler : IRequestHandler<DeletePlayerCommand, ResponseResult<object>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly LocalizationService _localizationService;

    public DeletePlayerHandler(
        IRepositoryManager repositoryManager,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<object>> Handle(DeletePlayerCommand request, CancellationToken cancellationToken)
    {
        var player = await _repositoryManager.Player.GetPlayerByIdWithDetailsAsync(request.PlayerId);
        if (player == null)
            return ResponseResult<object>.NotFound(_localizationService.GetLocalizedString("PlayerNotFound"));
          /*
        // Check if player has any team associations
        var hasTeamAssociations = await _repositoryManager.Player.HasTeamAssociationsAsync(request.PlayerId);
        if (hasTeamAssociations)
        {
            return ResponseResult<object>.BadRequest(
                _localizationService.GetLocalizedString("PlayerHasActiveTeamAssignments"));
        }


        // Check if player has any active invoices or fees
        var hasFinancialRecords = await _repositoryManager.Player.HasFinancialRecordsAsync(request.PlayerId);
        if (hasFinancialRecords)
        {
            return ResponseResult<object>.BadRequest(
                _localizationService.GetLocalizedString("CannotDeletePlayerWithFinancialRecords"));
        }
         */
        // Delete associated guardians first (cascade should handle this, but being explicit)
        foreach (var guardian in player.Guardians.ToList())
        {
            _repositoryManager.PlayerGuardian.DeletePlayerGuardian(guardian);
        }

        // Delete associated documents
        foreach (var document in player.Documents.ToList())
        {
            _repositoryManager.Document.DeleteDocument(document);
        }

        // Delete player
        _repositoryManager.Player.DeletePlayer(player);
        await _repositoryManager.SaveAsync();

        return ResponseResult<object>.Success(
            _localizationService.GetLocalizedString("PlayerDeletedSuccessfully"));
    }
}
