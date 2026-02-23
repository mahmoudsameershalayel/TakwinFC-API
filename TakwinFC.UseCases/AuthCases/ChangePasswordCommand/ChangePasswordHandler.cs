using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.AuthCases.ChangePasswordCommand
{
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, ResponseResult<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<ChangePasswordHandler> _logger;

        public ChangePasswordHandler(
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IEmailService emailService,
            LocalizationService localizationService,
            ILogger<ChangePasswordHandler> logger)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _localizationService = localizationService;
            _logger = logger;
        }

        public async Task<ResponseResult<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate passwords match
                if (request.Dto.NewPassword != request.Dto.ConfirmPassword)
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.BadRequest,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.PasswordsDoNotMatch));
                }

                // Validate new password is different from old password
                if (request.Dto.NewPassword == request.Dto.OldPassword)
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.BadRequest,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.NewPasswordSameAsOld));
                }

                // Get current user ID from claims
                var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.Unauthorized,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.Unauthorized));
                }

                // Get user from database
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.NotFound,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.UserNotFound));
                }

                // Verify old password
                var isOldPasswordCorrect = await _userManager.CheckPasswordAsync(user, request.Dto.OldPassword);
                if (!isOldPasswordCorrect)
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.BadRequest,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.OldPasswordIncorrect));
                }

                // Check password history
                var passwordHistory = PasswordHistoryHelper.GetPasswordHistory(user.PasswordHistory);
                var isPasswordInHistory = PasswordHistoryHelper.IsPasswordInHistory(
                    _userManager.PasswordHasher,
                    user,
                    request.Dto.NewPassword,
                    passwordHistory);

                if (isPasswordInHistory)
                {
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.BadRequest,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.PasswordRecentlyUsed));
                }

                // Remove old password
                var removeResult = await _userManager.RemovePasswordAsync(user);
                if (!removeResult.Succeeded)
                {
                    _logger.LogError("Failed to remove old password for user {UserId}", userId);
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.InternalServerError,
                        false,
                        _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
                }

                // Add new password
                var addResult = await _userManager.AddPasswordAsync(user, request.Dto.NewPassword);
                if (!addResult.Succeeded)
                {
                    var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to add new password for user {UserId}: {Errors}", userId, errors);
                    return ResponseResult<bool>.GetResult(
                        ResultCodeStatus.BadRequest,
                        false,
                        errors);
                }

                // Update password history
                var updatedUser = await _userManager.FindByIdAsync(userId);
                if (updatedUser != null)
                {
                    var newPasswordHash = updatedUser.PasswordHash!;
                    updatedUser.PasswordHistory = PasswordHistoryHelper.UpdatePasswordHistory(
                        newPasswordHash,
                        user.PasswordHistory);
                    updatedUser.UpdatedAt = DateTime.UtcNow;

                    var updateResult = await _userManager.UpdateAsync(updatedUser);
                    if (!updateResult.Succeeded)
                    {
                        _logger.LogWarning("Failed to update password history for user {UserId}", userId);
                    }
                }

                // Send confirmation email
                try
                {
                    var subject = _localizationService.GetLocalizedString("PasswordChangedEmailSubject")
                        ?? "Password Changed Successfully";
                    var emailBody = $@"
                        <html>
                        <body>
                            <h2>Password Changed Successfully</h2>
                            <p>Dear {user.FirstName} {user.LastName},</p>
                            <p>Your password has been successfully changed on {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC.</p>
                            <p>If you did not make this change, please contact our support team immediately.</p>
                            <br/>
                            <p>Best regards,<br/>TakwinFC Team</p>
                        </body>
                        </html>";

                    await _emailService.SendEmailAsync(user.Email!, subject, emailBody);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send password change confirmation email to user {UserId}", userId);
                    // Don't fail the operation if email fails
                }

                return ResponseResult<bool>.GetResult(
                    ResultCodeStatus.Success,
                    true,
                    _localizationService.GetLocalizedString(MessageLocalize.PasswordChangedSuccessfully));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while changing password");
                return ResponseResult<bool>.GetResult(
                    ResultCodeStatus.InternalServerError,
                    false,
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }
    }
}
