using FluentValidation;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerPhotoCommand;

/// <summary>
/// Validator for UploadPlayerPhotoCommand.
/// </summary>
public class UploadPlayerPhotoValidator : AbstractValidator<UploadPlayerPhotoCommand>
{
    private readonly LocalizationService _localizationService;

    public UploadPlayerPhotoValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        RuleFor(x => x.PlayerId)
            .GreaterThan(0).WithMessage(_localizationService.GetLocalizedString("InvalidPlayerId"));

        RuleFor(x => x.Photo)
            .NotNull().WithMessage(_localizationService.GetLocalizedString("PhotoFileRequired"))
            .Must(BeValidImageFile).WithMessage(_localizationService.GetLocalizedString("InvalidImageFile"))
            .Must(BeValidFileSize).WithMessage(_localizationService.GetLocalizedString("FileSizeExceedsLimit"));
    }

    private bool BeValidImageFile(Microsoft.AspNetCore.Http.IFormFile? file)
    {
        if (file == null)
            return false;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(fileExtension);
    }

    private bool BeValidFileSize(Microsoft.AspNetCore.Http.IFormFile? file)
    {
        if (file == null)
            return false;

        const long maxFileSize = 5 * 1024 * 1024; // 5MB
        return file.Length > 0 && file.Length <= maxFileSize;
    }
}
