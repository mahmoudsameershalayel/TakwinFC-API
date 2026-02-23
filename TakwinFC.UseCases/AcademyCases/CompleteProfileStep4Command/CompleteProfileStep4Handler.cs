using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep4Command
{
    public class CompleteProfileStep4Handler : IRequestHandler<CompleteProfileStep4Command, ResponseResult<CompleteProfileStep4ResponseDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<CompleteProfileStep4Handler> _logger;
        private readonly IFileStorageService _fileStorageService;

        public CompleteProfileStep4Handler(
            IRepositoryManager repositoryManager,
            UserManager<ApplicationUser> userManager,
            LocalizationService localizationService,
            ILogger<CompleteProfileStep4Handler> logger,
            IFileStorageService fileStorageService)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _localizationService = localizationService;
            _logger = logger;
            _fileStorageService = fileStorageService;
        }

        public async Task<ResponseResult<CompleteProfileStep4ResponseDto>> Handle(
            CompleteProfileStep4Command request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (request.Dto == null)
                    return ResponseResult<CompleteProfileStep4ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.InvalidRequest));

                var dto = request.Dto!;
                var user = await _userManager.FindByIdAsync(request.UserId);

                if (user == null || !user.AcademyId.HasValue)
                {
                    return ResponseResult<CompleteProfileStep4ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                var academy =  await _repositoryManager.Academy.GetAcademyById(user.AcademyId.Value);
                if (academy == null)
                {
                    return ResponseResult<CompleteProfileStep4ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                // Upload logo if provided
                string? logoUrl = academy.LogoUrl;
                if (dto.Logo != null)
                {
                    logoUrl = await _fileStorageService.UploadFileAsync(
                        dto.Logo,
                        $"academies/{academy.Id}/logo",
                        cancellationToken);
                }

                // Upload cover image if provided
                string? coverImageUrl = academy.CoverImageUrl;
                if (dto.CoverImage != null)
                {
                    coverImageUrl = await _fileStorageService.UploadFileAsync(
                        dto.CoverImage,
                        $"academies/{academy.Id}/cover",
                        cancellationToken);
                }

                // Update academy with Step 4 data
                academy.LogoUrl = logoUrl;
                academy.CoverImageUrl = coverImageUrl;
                academy.PrimaryColor = dto.PrimaryColor;
                academy.UpdatedAt = DateTime.UtcNow;

                _repositoryManager.Academy.UpdateAcademy(academy);

                // Update user profile completion step
                user.ProfileCompletionStep = 4;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await _repositoryManager.SaveAsync();

                var response = new CompleteProfileStep4ResponseDto
                {
                    CurrentStep = 4,
                    NextStep = 5,
                    LogoUrl = logoUrl,
                    CoverImageUrl = coverImageUrl
                };

                return ResponseResult<CompleteProfileStep4ResponseDto>.GetResult(
                    ResultCodeStatus.Success,
                    response,
                    _localizationService.GetLocalizedString(MessageLocalize.Step4SavedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile step 4 for user {UserId}", request.UserId);
                return ResponseResult<CompleteProfileStep4ResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
