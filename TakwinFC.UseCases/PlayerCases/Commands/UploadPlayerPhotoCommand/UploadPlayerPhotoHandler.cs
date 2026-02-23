using MediatR;
using TakwinFC.Contracts;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Services;

namespace TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerPhotoCommand;

/// <summary>
/// Handler for uploading a player's photo.
/// </summary>
public class UploadPlayerPhotoHandler : IRequestHandler<UploadPlayerPhotoCommand, ResponseResult<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly LocalizationService _localizationService;
    private readonly IFileStorageService _fileStorageService;

    public UploadPlayerPhotoHandler(
        IRepositoryManager repositoryManager,
        LocalizationService localizationService,
        IFileStorageService fileStorageService)
    {
        _repositoryManager = repositoryManager;
        _localizationService = localizationService;
        _fileStorageService = fileStorageService;
    }

    public async Task<ResponseResult<string>> Handle(UploadPlayerPhotoCommand request, CancellationToken cancellationToken)
    {
        var player = await _repositoryManager.Player.GetPlayerByIdAsync(request.PlayerId);
        if (player == null)
            return ResponseResult<string>.NotFound(_localizationService.GetLocalizedString("PlayerNotFound"));

        // Validate file
        if (request.Photo == null || request.Photo.Length == 0)
        {
            return ResponseResult<string>.BadRequest(
                _localizationService.GetLocalizedString("NoFileProvided"));
        }

        // Validate file size (max 5MB)
        const long maxFileSize = 5 * 1024 * 1024;
        if (request.Photo.Length > maxFileSize)
        {
            return ResponseResult<string>.BadRequest(
                _localizationService.GetLocalizedString("FileSizeExceedsLimit"));
        }

        // Validate file type (images only)
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var fileExtension = Path.GetExtension(request.Photo.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            return ResponseResult<string>.BadRequest(
                _localizationService.GetLocalizedString("InvalidFileType"));
        }

        // Delete old photo if exists
        if (!string.IsNullOrWhiteSpace(player.PhotoUrl))
        {
            await _fileStorageService.DeleteFileAsync(player.PhotoUrl);
        }

        // Upload new photo
        var folderPath = $"players/{player.AcademyId}/photos";
        var photoUrl = await _fileStorageService.UploadFileAsync(request.Photo, folderPath);

        // Update player photo URL
        player.PhotoUrl = photoUrl;
        player.UpdatedAt = DateTime.UtcNow;

        _repositoryManager.Player.UpdatePlayer(player);
        await _repositoryManager.SaveAsync();

        return ResponseResult<string>.Success(
            photoUrl,
            _localizationService.GetLocalizedString("PlayerPhotoUploadedSuccessfully"));
    }
}
