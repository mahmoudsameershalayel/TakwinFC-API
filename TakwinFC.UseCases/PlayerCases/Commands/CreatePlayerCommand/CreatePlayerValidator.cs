using FluentValidation;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.CreatePlayerCommand;

/// <summary>
/// Validator for CreatePlayerCommand.
/// </summary>
public class CreatePlayerValidator : AbstractValidator<CreatePlayerCommand>
{
    private readonly LocalizationService _localizationService;

    public CreatePlayerValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        // Personal Information Validation
        RuleFor(x => x.Dto.FirstNameEnglish)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("FirstNameRequired"))
            .Length(2, 100).WithMessage(_localizationService.GetLocalizedString("FirstNameMustBeBetween2And100Characters"))
            .Matches(@"^[\p{L}\s\-']+$").WithMessage(_localizationService.GetLocalizedString("FirstNameMustContainOnlyLetters"));

        RuleFor(x => x.Dto.LastNameEnglish)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("LastNameRequired"))
            .Length(2, 100).WithMessage(_localizationService.GetLocalizedString("LastNameMustBeBetween2And100Characters"))
            .Matches(@"^[\p{L}\s\-']+$").WithMessage(_localizationService.GetLocalizedString("LastNameMustContainOnlyLetters"));

        RuleFor(x => x.Dto.FirstNameArabic)
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.FirstNameArabic))
            .WithMessage(_localizationService.GetLocalizedString("FirstNameArabicMustBeBetween2And100Characters"));

        RuleFor(x => x.Dto.LastNameArabic)
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.LastNameArabic))
            .WithMessage(_localizationService.GetLocalizedString("LastNameArabicMustBeBetween2And100Characters"));

        RuleFor(x => x.Dto.DateOfBirth)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("DateOfBirthRequired"))
            .Must(BeValidDateOfBirth).WithMessage(_localizationService.GetLocalizedString("InvalidDateOfBirth"));

        RuleFor(x => x.Dto.Gender)
            .NotNull().WithMessage(_localizationService.GetLocalizedString("GenderRequired"))
            .IsInEnum().WithMessage(_localizationService.GetLocalizedString("InvalidGender"));

        RuleFor(x => x.Dto.NationalId)
            .Length(10, 50).When(x => !string.IsNullOrWhiteSpace(x.Dto.NationalId))
            .WithMessage(_localizationService.GetLocalizedString("NationalIdMustBeBetween10And50Characters"));

        RuleFor(x => x.Dto.Nationality)
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.Nationality))
            .WithMessage(_localizationService.GetLocalizedString("NationalityMustBeBetween2And100Characters"));

        // Contact Information Validation
        RuleFor(x => x.Dto.PlayerMobile)
            .Matches(@"^\+?[1-9]\d{1,14}$").When(x => !string.IsNullOrWhiteSpace(x.Dto.PlayerMobile))
            .WithMessage(_localizationService.GetLocalizedString("InvalidPhoneNumberFormat"));

        RuleFor(x => x.Dto.HomeAddress)
            .MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Dto.HomeAddress))
            .WithMessage(_localizationService.GetLocalizedString("HomeAddressCannotExceed500Characters"));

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

        // Guardian Validation
        RuleFor(x => x.Dto.Guardians)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("AtLeastOneGuardianRequired"))
            .Must(HaveAtLeastOnePrimaryGuardian).WithMessage(_localizationService.GetLocalizedString("AtLeastOnePrimaryGuardianRequired"));

        RuleForEach(x => x.Dto.Guardians).ChildRules(guardian =>
        {
            guardian.RuleFor(g => g.FullName)
                .NotEmpty().WithMessage(_localizationService.GetLocalizedString("GuardianNameRequired"))
                .Length(2, 100).WithMessage(_localizationService.GetLocalizedString("GuardianNameMustBeBetween2And100Characters"));

            guardian.RuleFor(g => g.PhoneNumber)
                .NotEmpty().WithMessage(_localizationService.GetLocalizedString("GuardianPhoneRequired"))
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage(_localizationService.GetLocalizedString("InvalidPhoneNumberFormat"));

            guardian.RuleFor(g => g.Email)
                .EmailAddress().When(g => !string.IsNullOrWhiteSpace(g.Email))
                .WithMessage(_localizationService.GetLocalizedString("InvalidEmailFormat"));

            guardian.RuleFor(g => g.RelationshipType)
                .NotNull().WithMessage(_localizationService.GetLocalizedString("GuardianRelationshipTypeRequired"));
        });
    }

    private bool BeValidDateOfBirth(DateTime dateOfBirth)
    {
        var age = DateTime.UtcNow.Year - dateOfBirth.Year;
        if (dateOfBirth > DateTime.UtcNow.AddYears(-age)) age--;

        return dateOfBirth <= DateTime.UtcNow && age >= 5 && age <= 25;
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

    private bool HaveAtLeastOnePrimaryGuardian(List<PlayerGuardianForCreateDto>? guardians)
    {
        if (guardians == null || !guardians.Any())
            return false;

        return guardians.Any(g => g.IsPrimary);
    }
}
