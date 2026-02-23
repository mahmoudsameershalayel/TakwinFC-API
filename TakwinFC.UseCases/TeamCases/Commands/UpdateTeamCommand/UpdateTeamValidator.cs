using FluentValidation;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.TeamCases.Commands.UpdateTeamCommand;

public class UpdateTeamValidator : AbstractValidator<UpdateTeamCommand>
{
    private readonly LocalizationService _localizationService;

    public UpdateTeamValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        RuleFor(x => x.Dto.Name)
            .Length(3, 100).When(x => !string.IsNullOrWhiteSpace(x.Dto.Name))
            .WithMessage(_localizationService.GetLocalizedString("NameMustBeBetween3And100Characters"))
            .Matches(@"^[\p{L}\p{N}\s]+$").When(x => !string.IsNullOrWhiteSpace(x.Dto.Name))
            .WithMessage(_localizationService.GetLocalizedString("NameMustBeAlphanumeric"));

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).When(x => x.Dto.BranchId.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("InvalidBranchId"));

        RuleFor(x => x.Dto.Season)
            .Matches(@"^\d{4}/\d{4}$").When(x => !string.IsNullOrWhiteSpace(x.Dto.Season))
            .WithMessage(_localizationService.GetLocalizedString("InvalidSeason"));

        RuleFor(x => x.Dto.AgeCategory)
            .Must(BeValidAgeCategory).When(x => !string.IsNullOrWhiteSpace(x.Dto.AgeCategory))
            .WithMessage(_localizationService.GetLocalizedString("InvalidAgeCategory"));

        RuleFor(x => x.Dto.Level)
            .Must(BeValidLevel).When(x => !string.IsNullOrWhiteSpace(x.Dto.Level))
            .WithMessage(_localizationService.GetLocalizedString("InvalidLevel"));

        RuleFor(x => x.Dto.Gender)
            .Must(BeValidGender).When(x => !string.IsNullOrWhiteSpace(x.Dto.Gender))
            .WithMessage(_localizationService.GetLocalizedString("InvalidGender"));

        RuleFor(x => x.Dto.MaxCapacity)
            .InclusiveBetween(10, 30).When(x => x.Dto.MaxCapacity.HasValue)
            .WithMessage(_localizationService.GetLocalizedString("MaxCapacityMustBeBetween10And30"));

        RuleFor(x => x.Dto.Formation)
            .Matches(@"^\d+-\d+(-\d+)*$").When(x => !string.IsNullOrWhiteSpace(x.Dto.Formation))
            .WithMessage(_localizationService.GetLocalizedString("InvalidFormation"));

        RuleFor(x => x.Dto.KitColor)
            .Matches(@"^#[0-9A-Fa-f]{6}$").When(x => !string.IsNullOrWhiteSpace(x.Dto.KitColor))
            .WithMessage(_localizationService.GetLocalizedString("InvalidKitColor"));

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
