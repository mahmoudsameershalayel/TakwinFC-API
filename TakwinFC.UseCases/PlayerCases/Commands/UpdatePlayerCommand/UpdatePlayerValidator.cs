using FluentValidation;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.UpdatePlayerCommand;

/// <summary>
/// Validator for UpdatePlayerCommand.
/// Validates only fields that are provided (supports partial updates).
/// </summary>
public class UpdatePlayerValidator : AbstractValidator<UpdatePlayerCommand>
{
    private readonly LocalizationService _localizationService;

    public UpdatePlayerValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        // Personal Information Validation
        RuleFor(x => x.Dto.FirstNameEnglish)
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.FirstNameEnglish))
            .WithMessage(_localizationService.GetLocalizedString("FirstNameMustBeBetween2And100Characters"))
            .Matches(@"^[\p{L}\s\-']+$").When(x => !string.IsNullOrWhiteSpace(x.Dto.FirstNameEnglish))
            .WithMessage(_localizationService.GetLocalizedString("FirstNameMustContainOnlyLetters"));

        RuleFor(x => x.Dto.LastNameEnglish)
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.LastNameEnglish))
            .WithMessage(_localizationService.GetLocalizedString("LastNameMustBeBetween2And100Characters"))
            .Matches(@"^[\p{L}\s\-']+$").When(x => !string.IsNullOrWhiteSpace(x.Dto.LastNameEnglish))
            .WithMessage(_localizationService.GetLocalizedString("LastNameMustContainOnlyLetters"));

        RuleFor(x => x.Dto.DateOfBirth)
            .Must(BeValidDateOfBirth).When(x => x.Dto.DateOfBirth.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("InvalidDateOfBirth"));

        RuleFor(x => x.Dto.NationalId)
            .Length(10, 50).When(x => !string.IsNullOrWhiteSpace(x.Dto.NationalId))
            .WithMessage(_localizationService.GetLocalizedString("NationalIdMustBeBetween10And50Characters"));

        // Contact Information Validation
        RuleFor(x => x.Dto.PlayerMobile)
            .Matches(@"^\+?[1-9]\d{1,14}$").When(x => !string.IsNullOrWhiteSpace(x.Dto.PlayerMobile))
            .WithMessage(_localizationService.GetLocalizedString("InvalidPhoneNumberFormat"));

        // Physical Profile Validation
        RuleFor(x => x.Dto.Height)
            .InclusiveBetween(50, 250).When(x => x.Dto.Height.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("HeightMustBeBetween50And250Cm"));

        RuleFor(x => x.Dto.Weight)
            .InclusiveBetween(10, 200).When(x => x.Dto.Weight.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("WeightMustBeBetween10And200Kg"));

        RuleFor(x => x.Dto.PhotoUrl)
            .Must(BeValidUrl).When(x => !string.IsNullOrWhiteSpace(x.Dto.PhotoUrl))
            .WithMessage(_localizationService.GetLocalizedString("InvalidPhotoUrl"));

        // Football Profile Validation
        RuleFor(x => x.Dto.ContractUrl)
            .Must(BeValidUrl).When(x => !string.IsNullOrWhiteSpace(x.Dto.ContractUrl))
            .WithMessage(_localizationService.GetLocalizedString("InvalidContractUrl"));

        RuleFor(x => x.Dto.PreviousClubs)
            .Must(BeValidPreviousClubs).When(x => x.Dto.PreviousClubs != null && x.Dto.PreviousClubs.Any())
            .WithMessage(_localizationService.GetLocalizedString("InvalidPreviousClubsData"));

        // Medical Information Validation
        RuleFor(x => x.Dto.MedicalCertificateUrl)
            .Must(BeValidUrl).When(x => !string.IsNullOrWhiteSpace(x.Dto.MedicalCertificateUrl))
            .WithMessage(_localizationService.GetLocalizedString("InvalidMedicalCertificateUrl"));

        RuleFor(x => x.Dto.MedicalCertificateExpiryDate)
            .GreaterThan(DateTime.UtcNow).When(x => x.Dto.MedicalCertificateExpiryDate.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("MedicalCertificateExpiryDateMustBeInFuture"));
    }

    private bool BeValidDateOfBirth(DateTime? dateOfBirth)
    {
        if (!dateOfBirth.HasValue)
            return true;

        var age = DateTime.UtcNow.Year - dateOfBirth.Value.Year;
        if (dateOfBirth.Value > DateTime.UtcNow.AddYears(-age)) age--;

        return dateOfBirth.Value <= DateTime.UtcNow && age >= 5 && age <= 25;
    }

    private bool BeValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }

    private bool BeValidPreviousClubs(List<PreviousClubDto>? clubs)
    {
        if (clubs == null || !clubs.Any())
            return true;

        foreach (var club in clubs)
        {
            if (string.IsNullOrWhiteSpace(club.ClubName))
                return false;

            if (club.YearFrom.HasValue && (club.YearFrom.Value < 1900 || club.YearFrom.Value > DateTime.UtcNow.Year))
                return false;

            if (club.YearTo.HasValue && (club.YearTo.Value < 1900 || club.YearTo.Value > DateTime.UtcNow.Year))
                return false;

            if (club.YearFrom.HasValue && club.YearTo.HasValue && club.YearFrom.Value > club.YearTo.Value)
                return false;
        }

        return true;
    }
}
