using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep1Command
{
    public class CompleteProfileStep1Handler : IRequestHandler<CompleteProfileStep1Command, ResponseResult<CompleteProfileStep1ResponseDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<CompleteProfileStep1Handler> _logger;

        public CompleteProfileStep1Handler(
            IRepositoryManager repositoryManager,
            UserManager<ApplicationUser> userManager,
            LocalizationService localizationService,
            ILogger<CompleteProfileStep1Handler> logger)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<CompleteProfileStep1ResponseDto>> Handle(
            CompleteProfileStep1Command request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;
                var user = await _userManager.FindByIdAsync(request.UserId);

                if (user == null)
                {
                    return ResponseResult<CompleteProfileStep1ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                if (!user.AcademyId.HasValue)
                {
                    return ResponseResult<CompleteProfileStep1ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                var academy = await _repositoryManager.Academy.GetAcademyById(user.AcademyId.Value);
                if (academy == null)
                {
                    return ResponseResult<CompleteProfileStep1ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                // Update academy with Step 1 data
                academy.Name = dto.AcademyName;
                academy.FoundedYear = dto.FoundedYear;
                academy.CommercialRegistration = dto.CommercialRegistration;
                academy.TaxNumber = dto.TaxNumber;
                academy.UpdatedAt = DateTime.UtcNow;

                _repositoryManager.Academy.UpdateAcademy(academy);

                // Update user profile completion step
                user.ProfileCompletionStep = 1;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await _repositoryManager.SaveAsync();

                var response = new CompleteProfileStep1ResponseDto
                {
                    CurrentStep = 1,
                    NextStep = 2
                };

                return ResponseResult<CompleteProfileStep1ResponseDto>.GetResult(
                    ResultCodeStatus.Success,
                    response,
                    _localizationService.GetLocalizedString(MessageLocalize.Step1SavedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile step 1 for user {UserId}", request.UserId);
                return ResponseResult<CompleteProfileStep1ResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
