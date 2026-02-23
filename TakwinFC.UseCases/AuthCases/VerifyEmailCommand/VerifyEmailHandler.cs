using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.VerifyEmailCommand
{
    public class VerifyEmailHandler : IRequestHandler<VerifyEmailCommand, ResponseResult<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<VerifyEmailHandler> _logger;

        public VerifyEmailHandler(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            LocalizationService localizationService,
            ILogger<VerifyEmailHandler> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<bool>> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;

                var user = await _userManager.FindByIdAsync(dto.UserId);
                if (user == null)
                {
                    return ResponseResult<bool>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.InvalidVerificationLink));
                }

                if (user.EmailConfirmed)
                {
                    return ResponseResult<bool>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.EmailAlreadyVerified));
                }

                // Check if token is expired (24 hours)
                if (DateTime.UtcNow - user.CreatedAt > TimeSpan.FromHours(24))
                {
                    return ResponseResult<bool>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.VerificationLinkExpired));
                }

                // Decode token
                var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));

                var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return ResponseResult<bool>.BadRequest(errors);
                }

                // Send welcome email
                await _emailService.SendWelcomeEmailAsync(user.Email!, user.FirstName);

                _logger.LogInformation("Email verified successfully for user {Email}", user.Email);

                return ResponseResult<bool>.GetResult(
                    ResultCodeStatus.Success,
                    true,
                    _localizationService.GetLocalizedString(MessageLocalize.EmailVerifiedSuccess));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during email verification for user {UserId}", request.Dto?.UserId);
                return ResponseResult<bool>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
