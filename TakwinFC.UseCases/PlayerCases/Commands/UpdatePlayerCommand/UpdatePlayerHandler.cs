using AutoMapper;
using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Services;
using System.Text.Json;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.PlayerCases.Commands.UpdatePlayerCommand;

/// <summary>
/// Handler for updating player information.
/// </summary>
public class UpdatePlayerHandler : IRequestHandler<UpdatePlayerCommand, ResponseResult<PlayerDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly LocalizationService _localizationService;

    public UpdatePlayerHandler(
        IRepositoryManager repositoryManager,
        IMapper mapper,
        LocalizationService localizationService)
    {
        _repositoryManager = repositoryManager;
        _mapper = mapper;
        _localizationService = localizationService;
    }

    public async Task<ResponseResult<PlayerDto>> Handle(UpdatePlayerCommand request, CancellationToken cancellationToken)
    {
        var player = await _repositoryManager.Player.GetPlayerByIdWithDetailsAsync(request.PlayerId);
        if (player == null)
            return ResponseResult<PlayerDto>.NotFound(_localizationService.GetLocalizedString("PlayerNotFound"));

        /*
        // If NationalId changed, check uniqueness
        if (!string.IsNullOrWhiteSpace(request.Dto.NationalId) && request.Dto.NationalId != player.NationalId)
        {
            var existingPlayer = await _repositoryManager.Player.GetPlayerByNationalIdAsync(request.Dto.NationalId);
            if (existingPlayer != null && existingPlayer.Id != player.Id)
            {
                return ResponseResult<PlayerDto>.BadRequest(
                    _localizationService.GetLocalizedString("NationalIdAlreadyExists"));
            }
        }  */

        // Validate age requirements if DateOfBirth is being updated
        if (request.Dto.DateOfBirth.HasValue)
        {
            var age = DateTime.UtcNow.Year - request.Dto.DateOfBirth.Value.Year;
            if (request.Dto.DateOfBirth.Value > DateTime.UtcNow.AddYears(-age)) age--;

            if (age < 5 || age > 25)
            {
                return ResponseResult<PlayerDto>.BadRequest(
                    _localizationService.GetLocalizedString("PlayerAgeMustBeBetween5And25"));
            }
        }

        // Validate medical certificate expiry date is in the future if provided
        if (request.Dto.MedicalCertificateExpiryDate.HasValue &&
            request.Dto.MedicalCertificateExpiryDate.Value < DateTime.UtcNow)
        {
            return ResponseResult<PlayerDto>.BadRequest(
                _localizationService.GetLocalizedString("MedicalCertificateExpired"));
        }

        // Apply partial updates
        if (!string.IsNullOrWhiteSpace(request.Dto.FirstNameEnglish))
        {
            player.FirstNameEnglish = request.Dto.FirstNameEnglish;
            player.FirstName = request.Dto.FirstNameEnglish;
        }

        if (!string.IsNullOrWhiteSpace(request.Dto.LastNameEnglish))
        {
            player.LastNameEnglish = request.Dto.LastNameEnglish;
            player.LastName = request.Dto.LastNameEnglish;
        }

        if (request.Dto.FirstNameArabic != null)
            player.FirstNameArabic = request.Dto.FirstNameArabic;

        if (request.Dto.LastNameArabic != null)
            player.LastNameArabic = request.Dto.LastNameArabic;

        if (request.Dto.DateOfBirth.HasValue)
            player.DateOfBirth = request.Dto.DateOfBirth.Value;

        if (request.Dto.Gender.HasValue)
            player.Gender = (Gender)request.Dto.Gender.Value;

        if (request.Dto.Nationality != null)
            player.Nationality = request.Dto.Nationality;

        if (request.Dto.NationalId != null)
            player.NationalId = request.Dto.NationalId;

        if (request.Dto.PreferredLanguage != null)
            player.PreferredLanguage = request.Dto.PreferredLanguage;

        // Contact Information
        if (request.Dto.PlayerMobile != null)
            player.PlayerMobile = request.Dto.PlayerMobile;

        if (request.Dto.HomeAddress != null)
            player.HomeAddress = request.Dto.HomeAddress;

        if (request.Dto.City != null)
            player.City = request.Dto.City;

        if (request.Dto.Country != null)
            player.Country = request.Dto.Country;

        if (request.Dto.District != null)
            player.District = request.Dto.District;

        // Physical Profile
        if (request.Dto.Height.HasValue)
            player.Height = request.Dto.Height;

        if (request.Dto.Weight.HasValue)
            player.Weight = request.Dto.Weight;

        if (request.Dto.BloodType.HasValue)
            player.BloodType = (BloodType)request.Dto.BloodType.Value;

        if (request.Dto.ShirtSize.HasValue)
            player.ShirtSize = (ShirtSize)request.Dto.ShirtSize.Value;

        if (request.Dto.ShoeSize.HasValue)
            player.ShoeSize = (ShoeSize)request.Dto.ShoeSize.Value;

        if (request.Dto.PhotoUrl != null)
            player.PhotoUrl = request.Dto.PhotoUrl;

        // Football Profile
        if (request.Dto.PrimaryPosition.HasValue)
            player.PrimaryPosition = (Position)request.Dto.PrimaryPosition.Value;

        if (request.Dto.SecondaryPosition.HasValue)
            player.SecondaryPosition = (Position)request.Dto.SecondaryPosition.Value;

        if (request.Dto.PreferredFoot.HasValue)
            player.PreferredFoot = (PreferredFoot)request.Dto.PreferredFoot.Value;

        if (request.Dto.PreviousClubs != null)
        {
            player.PreviousClubs = request.Dto.PreviousClubs.Any()
                ? JsonSerializer.Serialize(request.Dto.PreviousClubs)
                : null;
        }

        if (request.Dto.RegistrationDate.HasValue)
            player.RegistrationDate = request.Dto.RegistrationDate;

        if (request.Dto.ContractUrl != null)
            player.ContractUrl = request.Dto.ContractUrl;

        // Medical Information
        if (request.Dto.Allergies != null)
            player.Allergies = request.Dto.Allergies;

        if (request.Dto.ChronicConditions != null)
            player.ChronicConditions = request.Dto.ChronicConditions;

        if (request.Dto.Medications != null)
            player.Medications = request.Dto.Medications;

        if (request.Dto.InjuriesHistory != null)
            player.InjuriesHistory = request.Dto.InjuriesHistory;

        if (request.Dto.MedicalCertificateUrl != null)
            player.MedicalCertificateUrl = request.Dto.MedicalCertificateUrl;

        if (request.Dto.MedicalCertificateExpiryDate.HasValue)
            player.MedicalCertificateExpiryDate = request.Dto.MedicalCertificateExpiryDate;

        if (request.Dto.DoctorNotes != null)
            player.DoctorNotes = request.Dto.DoctorNotes;

        if (request.Dto.InsuranceInformation != null)
            player.InsuranceInformation = request.Dto.InsuranceInformation;

        // Academic Information
        if (request.Dto.SchoolName != null)
            player.SchoolName = request.Dto.SchoolName;

        if (request.Dto.Grade != null)
            player.Grade = request.Dto.Grade;

        if (request.Dto.AcademicPerformanceNotes != null)
            player.AcademicPerformanceNotes = request.Dto.AcademicPerformanceNotes;

        // Status
        if (request.Dto.Status != null)
            player.Status = request.Dto.Status;

        if (request.Dto.IsActive.HasValue)
            player.IsActive = request.Dto.IsActive.Value;

        player.UpdatedAt = DateTime.UtcNow;

        _repositoryManager.Player.UpdatePlayer(player);
        await _repositoryManager.SaveAsync();

        var updatedPlayer = await _repositoryManager.Player.GetPlayerByIdWithDetailsAsync(player.Id);
        var playerDto = _mapper.Map<PlayerDto>(updatedPlayer);

        return ResponseResult<PlayerDto>.Success(
            playerDto,
            _localizationService.GetLocalizedString("PlayerUpdatedSuccessfully"));
    }
}
