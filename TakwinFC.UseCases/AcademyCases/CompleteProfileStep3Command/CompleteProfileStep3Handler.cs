using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep3Command
{
    public class CompleteProfileStep3Handler : IRequestHandler<CompleteProfileStep3Command, ResponseResult<CompleteProfileStep3ResponseDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<CompleteProfileStep3Handler> _logger;

        public CompleteProfileStep3Handler(
            IRepositoryManager repositoryManager,
            UserManager<ApplicationUser> userManager,
            LocalizationService localizationService,
            ILogger<CompleteProfileStep3Handler> logger)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<CompleteProfileStep3ResponseDto>> Handle(
            CompleteProfileStep3Command request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;
                var user = await _userManager.FindByIdAsync(request.UserId);

                if (user == null || !user.AcademyId.HasValue)
                {
                    return ResponseResult<CompleteProfileStep3ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                var academy = await _repositoryManager.Academy.GetAcademyById(user.AcademyId.Value);
                if (academy == null)
                {
                    return ResponseResult<CompleteProfileStep3ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                // Update academy with Step 3 data
                academy.Country = dto.Country;
                academy.City = dto.City;
                academy.District = dto.District;
                academy.Address = dto.Address;
                academy.Latitude = dto.Latitude;
                academy.Longitude = dto.Longitude;
                academy.UpdatedAt = DateTime.UtcNow;

                _repositoryManager.Academy.UpdateAcademy(academy);

                // Update user profile completion step
                user.ProfileCompletionStep = 3;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await _repositoryManager.SaveAsync();

                var response = new CompleteProfileStep3ResponseDto
                {
                    CurrentStep = 3,
                    NextStep = 4
                };

                return ResponseResult<CompleteProfileStep3ResponseDto>.GetResult(
                    ResultCodeStatus.Success,
                    response,
                    _localizationService.GetLocalizedString(MessageLocalize.Step3SavedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile step 3 for user {UserId}", request.UserId);
                return ResponseResult<CompleteProfileStep3ResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
