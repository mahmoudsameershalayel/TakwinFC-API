using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep5Command
{
    public class CompleteProfileStep5Handler : IRequestHandler<CompleteProfileStep5Command, ResponseResult<CompleteProfileStep5ResponseDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<CompleteProfileStep5Handler> _logger;

        public CompleteProfileStep5Handler(
            IRepositoryManager repositoryManager,
            UserManager<ApplicationUser> userManager,
            LocalizationService localizationService,
            ILogger<CompleteProfileStep5Handler> logger)
        {
            _repositoryManager = repositoryManager;
            _userManager = userManager;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<CompleteProfileStep5ResponseDto>> Handle(
            CompleteProfileStep5Command request,
            CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;
                var user = await _userManager.FindByIdAsync(request.UserId);

                if (user == null || !user.AcademyId.HasValue)
                {
                    return ResponseResult<CompleteProfileStep5ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                var academy = await _repositoryManager.Academy.GetAcademyById(user.AcademyId.Value);
                if (academy == null)
                {
                    return ResponseResult<CompleteProfileStep5ResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.AcademyNotFound));
                }

                // Update academy with Step 5 data
                academy.About = dto.About;
                academy.Facilities = dto.Facilities;
                academy.TrainingPhilosophy = dto.TrainingPhilosophy;
                academy.Achievements = dto.Achievements;
                academy.UpdatedAt = DateTime.UtcNow;

                _repositoryManager.Academy.UpdateAcademy(academy);

                // Mark profile as completed
                user.ProfileCompletionStep = 5;
                user.NeedsProfileCompletion = false;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                await _repositoryManager.SaveAsync();

                _logger.LogInformation("User {UserId} completed academy profile for academy {AcademyId}",
                    user.Id, academy.Id);

                var response = new CompleteProfileStep5ResponseDto
                {
                    ProfileCompleted = true,
                    AcademyId = academy.Id
                };

                return ResponseResult<CompleteProfileStep5ResponseDto>.GetResult(
                    ResultCodeStatus.Success,
                    response,
                    _localizationService.GetLocalizedString(MessageLocalize.ProfileCompletedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving profile step 5 for user {UserId}", request.UserId);
                return ResponseResult<CompleteProfileStep5ResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
