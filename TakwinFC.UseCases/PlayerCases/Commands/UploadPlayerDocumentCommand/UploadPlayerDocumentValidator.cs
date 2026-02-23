using FluentValidation;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerDocumentCommand;

/// <summary>
/// Validator for UploadPlayerDocumentCommand.
/// </summary>
public class UploadPlayerDocumentValidator : AbstractValidator<UploadPlayerDocumentCommand>
{
    private readonly LocalizationService _localizationService;

    public UploadPlayerDocumentValidator(LocalizationService localizationService)
    {
        _localizationService = localizationService;

        RuleFor(x => x.PlayerId)
            .GreaterThan(0).WithMessage(_localizationService.GetLocalizedString("InvalidPlayerId"));

        RuleFor(x => x.DocumentType)
            .Must(BeValidDocumentType).WithMessage(_localizationService.GetLocalizedString("InvalidDocumentType"));

        RuleFor(x => x.File)
            .NotNull().WithMessage(_localizationService.GetLocalizedString("DocumentFileRequired"))
            .Must(BeValidDocumentFile).WithMessage(_localizationService.GetLocalizedString("InvalidDocumentFile"))
            .Must(BeValidFileSize).WithMessage(_localizationService.GetLocalizedString("FileSizeExceedsLimit"));

        RuleFor(x => x.UploadedByUserId)
            .GreaterThan(0).WithMessage(_localizationService.GetLocalizedString("InvalidUserId"));
    }

    private bool BeValidDocumentType(int documentType)
    {
        return Enum.IsDefined(typeof(DocumentType), documentType);
    }

    private bool BeValidDocumentFile(Microsoft.AspNetCore.Http.IFormFile? file)
    {
        if (file == null)
            return false;

        var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(fileExtension);
    }

    private bool BeValidFileSize(Microsoft.AspNetCore.Http.IFormFile? file)
    {
        if (file == null)
            return false;

        const long maxFileSize = 10 * 1024 * 1024; // 10MB
        return file.Length > 0 && file.Length <= maxFileSize;
    }
}
