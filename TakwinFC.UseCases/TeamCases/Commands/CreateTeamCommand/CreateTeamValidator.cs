using FluentValidation;
using System.Text.RegularExpressions;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.CreateTeamCommand;

public class CreateTeamValidator : AbstractValidator<CreateTeamCommand>
{
    private readonly LocalizationService _localizationService;

    public CreateTeamValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("NameIsRequired"))
            .Length(3, 100).WithMessage(_localizationService.GetLocalizedString("NameMustBeBetween3And100Characters"))
            .Matches(@"^[\p{L}\p{N}\s]+$").WithMessage(_localizationService.GetLocalizedString("NameMustBeAlphanumeric"));

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage(_localizationService.GetLocalizedString("BranchIdIsRequired"));

        RuleFor(x => x.Dto.Season)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("SeasonIsRequired"))
            .Matches(@"^\d{4}/\d{4}$").WithMessage(_localizationService.GetLocalizedString("InvalidSeason"));

        RuleFor(x => x.Dto.AgeCategory)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("AgeCategoryIsRequired"))
            .Must(BeValidAgeCategory).WithMessage(_localizationService.GetLocalizedString("InvalidAgeCategory"));

        RuleFor(x => x.Dto.Level)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("LevelIsRequired"))
            .Must(BeValidLevel).WithMessage(_localizationService.GetLocalizedString("InvalidLevel"));

        RuleFor(x => x.Dto.Gender)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("GenderIsRequired"))
            .Must(BeValidGender).WithMessage(_localizationService.GetLocalizedString("InvalidGender"));

        RuleFor(x => x.Dto.MaxCapacity)
            .InclusiveBetween(10, 30).WithMessage(_localizationService.GetLocalizedString("MaxCapacityMustBeBetween10And30"));

        RuleFor(x => x.Dto.Formation)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("FormationIsRequired"))
            .Matches(@"^\d+-\d+(-\d+)*$").WithMessage(_localizationService.GetLocalizedString("InvalidFormation"));

        RuleFor(x => x.Dto.KitColor)
            .NotEmpty().WithMessage(_localizationService.GetLocalizedString("KitColorIsRequired"))
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage(_localizationService.GetLocalizedString("InvalidKitColor"));

        RuleFor(x => x.Dto.CoachId)
            .GreaterThan(0).When(x => x.Dto.CoachId.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("InvalidCoachId"));

        RuleFor(x => x.Dto.ImageUrl)
            .Must(BeValidUrl).When(x => !string.IsNullOrWhiteSpace(x.Dto.ImageUrl))
            .WithMessage(_localizationService.GetLocalizedString("InvalidImageUrl"));
    }

    private bool BeValidAgeCategory(string? ageCategory)
    {
        if (string.IsNullOrWhiteSpace(ageCategory))
            return false;

        var validCategories = new[] { "U8", "U10", "U12", "U14", "U16", "U18", "Senior" };
        return validCategories.Contains(ageCategory);
    }

    private bool BeValidLevel(string? level)
    {
        if (string.IsNullOrWhiteSpace(level))
            return false;

        var validLevels = new[] { "beginner", "intermediate", "advanced" };
        return validLevels.Contains(level);
    }

    private bool BeValidGender(string? gender)
    {
        if (string.IsNullOrWhiteSpace(gender))
            return false;

        var validGenders = new[] { "boys", "girls", "mixed" };
        return validGenders.Contains(gender);
    }

    private bool BeValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}
