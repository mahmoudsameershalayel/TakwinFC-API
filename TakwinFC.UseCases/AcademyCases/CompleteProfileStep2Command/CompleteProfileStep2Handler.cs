using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep2Command
{
    public class CompleteProfileStep2Handler : IRequestHandler<CompleteProfileStep2Command, ResponseResult<CompleteProfileStep2ResponseDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<CompleteProfileStep2Handler> _logger;

        public CompleteProfileStep2Handler(
            IRepositoryManager repositoryManager,
            UserManager<ApplicationUser> userManager,
            LocalizationService localizationService,
            ILogger<CompleteProfileStep2Handler> logger)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<CompleteProfileStep2ResponseDto>> Handle(
            CompleteProfileStep2Command request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;
                var user = await _userManager.FindByIdAsync(request.UserId);

                if (user == null || !user.AcademyId.HasValue)
                {
                    return ResponseResult<CompleteProfileStep2ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                var academy = await _repositoryManager.Academy.GetAcademyById(user.AcademyId.Value);
                if (academy == null)
                {
                    return ResponseResult<CompleteProfileStep2ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                // Update academy with Step 2 data
                academy.Email = dto.Email;
                academy.Website = dto.Website;
                academy.Phone = dto.PhoneNumbers.FirstOrDefault();
                academy.PhoneNumbers = JsonSerializer.Serialize(dto.PhoneNumbers);
                academy.SocialMedia = dto.SocialMedia != null ? JsonSerializer.Serialize(dto.SocialMedia) : null;
                academy.UpdatedAt = DateTime.UtcNow;

                _repositoryManager.Academy.UpdateAcademy(academy);

                // Update user profile completion step
                user.ProfileCompletionStep = 2;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await _repositoryManager.SaveAsync();

                var response = new CompleteProfileStep2ResponseDto
                {
                    CurrentStep = 2,
                    NextStep = 3
                };

                return ResponseResult<CompleteProfileStep2ResponseDto>.GetResult(
                    ResultCodeStatus.Success,
                    response,
                    _localizationService.GetLocalizedString(MessageLocalize.Step2SavedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile step 2 for user {UserId}", request.UserId);
                return ResponseResult<CompleteProfileStep2ResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
