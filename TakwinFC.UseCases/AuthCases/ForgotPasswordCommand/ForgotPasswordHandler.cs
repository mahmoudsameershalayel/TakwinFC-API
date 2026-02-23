using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.ForgotPasswordCommand
{
    public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, ResponseResult<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly LocalizationService _localizationService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ForgotPasswordHandler> _logger;

        public ForgotPasswordHandler(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            LocalizationService localizationService,
            IConfiguration configuration,
            ILogger<ForgotPasswordHandler> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _localizationService = localizationService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResponseResult<bool>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Dto.Email);

            if (user == null)
            {
                // Return success anyway (security best practice - don't reveal if email exists)
                return ResponseResult<bool>.Success(
                    true,
                    _localizationService.GetLocalizedString(MessageLocalize.ForgotPasswordEmailSent));
            }

            // Generate secure token
            var token = Guid.NewGuid().ToString("N");

            // Set expiry (1 hour from now)
            var expiry = DateTime.UtcNow.AddHours(1);

            // Update user properties
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = expiry;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                _logger.LogError("Failed to update user with reset token for email: {Email}", request.Dto.Email);
                return ResponseResult<bool>.InternalServerError(
                    _localizationService.GetLocalizedString(MessageLocalize.PasswordResetFailed));
            }

            // Build reset link
            var frontendUrl = _configuration["Frontend:Url"];
            var resetLink = $"{frontendUrl}/reset-password?userId={user.Id}&token={token}";

            // Send email
            await _emailService.SendPasswordResetEmailAsync(user.Email, user.FirstName, resetLink);

            return ResponseResult<bool>.Success(
                true,
                _localizationService.GetLocalizedString(MessageLocalize.ForgotPasswordEmailSent));
        }
    }
}
