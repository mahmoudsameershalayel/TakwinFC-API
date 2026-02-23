using AutoMapper;
using MediatR;
using Takwin.Data.DBEntities;
using TakwinFC.Contracts;
using TakwinFC.Data.DBEntities;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.CreatePlayerCommand;

/// <summary>
/// Handler for creating a new player.
/// </summary>
public class CreatePlayerHandler : IRequestHandler<CreatePlayerCommand, ResponseResult<PlayerDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;
    private readonly IEmailService _emailService;

    public CreatePlayerHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService,
        IEmailService emailService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
        _emailService = emailService;
    }

    public async Task<ResponseResult<PlayerDto>> Handle(CreatePlayerCommand request, CancellationToken cancellationToken)
    {
        // Validate academy exists
        var academy = await _repositoryManager.Academy.GetAcademyById(request.AcademyId);
        if (academy == null)
        {
            return ResponseResult<PlayerDto>.NotFound(
                _localizationService.GetLocalizedString("AcademyNotFound"));
        }

        /*// Check national ID uniqueness if provided
        if (!string.IsNullOrWhiteSpace(request.Dto.NationalId))
        {
            var existingPlayer = await _repositoryManager.Player.GetPlayerByIdAsync(request.Dto.NationalId);
            if (existingPlayer != null)
            {
                return ResponseResult<PlayerDto>.BadRequest(
                    _localizationService.GetLocalizedString("NationalIdAlreadyExists"));
            }
        }    */

        // Validate age requirements (player must be between 5 and 25 years old)
        var age = DateTime.UtcNow.Year - request.Dto.DateOfBirth.Year;
        if (request.Dto.DateOfBirth > DateTime.UtcNow.AddYears(-age)) age--;

        if (age < 5 || age > 25)
        {
            return ResponseResult<PlayerDto>.BadRequest(
                _localizationService.GetLocalizedString("PlayerAgeMustBeBetween5And25"));
        }

        // Validate at least one guardian is provided
        if (request.Dto.Guardians == null || !request.Dto.Guardians.Any())
        {
            return ResponseResult<PlayerDto>.BadRequest(
                _localizationService.GetLocalizedString("AtLeastOneGuardianRequired"));
        }

        // Validate at least one primary guardian exists
        if (!request.Dto.Guardians.Any(g => g.IsPrimary))
        {
            return ResponseResult<PlayerDto>.BadRequest(
                _localizationService.GetLocalizedString("AtLeastOnePrimaryGuardianRequired"));
        }

        // Validate medical certificate expiry date is in the future if provided
        if (request.Dto.MedicalCertificateExpiryDate.HasValue &&
            request.Dto.MedicalCertificateExpiryDate.Value < DateTime.UtcNow)
        {
            return ResponseResult<PlayerDto>.BadRequest(
                _localizationService.GetLocalizedString("MedicalCertificateExpired"));
        }

        // Map DTO to Player entity
        var player = _mapper.Map<Player>(request.Dto);
        player.AcademyId = request.AcademyId;
        player.Status = "active";
        player.IsActive = true;
        player.CreatedAt = DateTime.UtcNow;
        player.RegistrationDate = request.Dto.RegistrationDate ?? DateTime.UtcNow;

        // Map guardians
        var guardians = new List<PlayerGuardian>();
        foreach (var guardianDto in request.Dto.Guardians)
        {
            var guardian = _mapper.Map<PlayerGuardian>(guardianDto);
            guardian.CreatedAt = DateTime.UtcNow;
            guardians.Add(guardian);
        }

        // Create player with guardians
        _repositoryManager.Player.CreatePlayer(player);
        await _repositoryManager.SaveAsync();

        // Add guardians after player is created (to get PlayerId)
        foreach (var guardian in guardians)
        {
            guardian.PlayerId = player.Id;
            _repositoryManager.PlayerGuardian.CreatePlayerGuardian(guardian);
        }
        await _repositoryManager.SaveAsync();

        // Reload player with details for response
        var createdPlayer = await _repositoryManager.Player.GetPlayerByIdWithDetailsAsync(player.Id);
        var playerDto = _mapper.Map<PlayerDto>(createdPlayer);

        // Send email notification to primary guardian
        try
        {
            var primaryGuardian = request.Dto.Guardians.First(g => g.IsPrimary);
            var playerFullName = $"{request.Dto.FirstNameArabic} {request.Dto.LastNameArabic}";
            var language = request.Dto.PreferredLanguage ?? "ar";

            await _emailService.SendPlayerRegistrationEmailAsync(
                primaryGuardian.Email,
                primaryGuardian.FullName,
                playerFullName,
                academy.Name,
                language);
        }
        catch
        {
            // Email failure should not break registration
        }

        return ResponseResult<PlayerDto>.Success(
            playerDto,
            _localizationService.GetLocalizedString("PlayerCreatedSuccessfully"));
    }
}
