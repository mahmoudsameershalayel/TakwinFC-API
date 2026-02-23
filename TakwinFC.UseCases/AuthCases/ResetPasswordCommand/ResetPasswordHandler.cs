using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.ResetPasswordCommand
{
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, ResponseResult<bool>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly LocalizationService _localization;
        private readonly PasswordHasher<ApplicationUser> _passwordHasher;

        public ResetPasswordHandler(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            LocalizationService localization)
        {
            _userManager = userManager;
            _emailService = emailService;
            _localization = localization;
            _passwordHasher = new PasswordHasher<ApplicationUser>();
        }

        public async Task<ResponseResult<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            // Step 5.1: Validate Token and User
            var user = await _userManager.FindByIdAsync(request.Dto.UserId);
            if (user == null)
            {
                return ResponseResult<bool>.BadRequest(
                    _localization.GetLocalizedString(MessageLocalize.UserNotFound));
            }

            if (string.IsNullOrEmpty(user.PasswordResetToken) || user.PasswordResetToken != request.Dto.Token)
            {
                return ResponseResult<bool>.BadRequest(
                    _localization.GetLocalizedString(MessageLocalize.InvalidOrExpiredResetToken));
            }

            if (user.PasswordResetTokenExpiry == null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                return ResponseResult<bool>.BadRequest(
                    _localization.GetLocalizedString(MessageLocalize.InvalidOrExpiredResetToken));
            }

            // Step 5.2: Verify Password History
            List<string> passwordHistory = null;
            if (!string.IsNullOrEmpty(user.PasswordHistory))
            {
                passwordHistory = JsonSerializer.Deserialize<List<string>>(user.PasswordHistory);
            }

            if (passwordHistory == null)
            {
                passwordHistory = new List<string>();
            }

            // Check against last 5 passwords
            foreach (var hashedPassword in passwordHistory.Take(5))
            {
                var verificationResult = _passwordHasher.VerifyHashedPassword(user, hashedPassword, request.Dto.NewPassword);
                if (verificationResult == PasswordVerificationResult.Success)
                {
                    return ResponseResult<bool>.BadRequest(
                        _localization.GetLocalizedString(MessageLocalize.PasswordReusedFromHistory));
                }
            }

            // Step 5.3: Update Password
            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                return ResponseResult<bool>.BadRequest(
                    _localization.GetLocalizedString(MessageLocalize.PasswordResetFailed));
            }

            var addPasswordResult = await _userManager.AddPasswordAsync(user, request.Dto.NewPassword);
            if (!addPasswordResult.Succeeded)
            {
                var errors = string.Join(", ", addPasswordResult.Errors.Select(e => e.Description));
                return ResponseResult<bool>.BadRequest(errors);
            }

            // Step 5.4: Update Password History
            // Get the new password hash
            var updatedUser = await _userManager.FindByIdAsync(user.Id);
            var newPasswordHash = updatedUser.PasswordHash;

            // Add to history list (at beginning)
            passwordHistory.Insert(0, newPasswordHash);

            // Keep only last 5
            if (passwordHistory.Count > 5)
            {
                passwordHistory = passwordHistory.Take(5).ToList();
            }

            // Serialize back to JSON
            user.PasswordHistory = JsonSerializer.Serialize(passwordHistory);

            // Step 5.5: Clear Reset Token
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            await _userManager.UpdateAsync(user);

            // Step 5.6: Send Confirmation Email
            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #4CAF50;'>Password Changed Successfully</h2>
                    <p>Hello {user.FirstName},</p>
                    <p>Your password has been changed successfully.</p>
                    <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                        <p style='margin: 5px 0;'><strong>Time:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC</p>
                        <p style='margin: 5px 0;'><strong>Email:</strong> {user.Email}</p>
                    </div>
                    <p style='color: #d32f2f; font-weight: bold;'>
                        ⚠️ If you didn't make this change, please contact support immediately.
                    </p>
                </div>";

            await _emailService.SendEmailAsync(user.Email, "Password Changed Successfully", emailBody);

            return ResponseResult<bool>.Success(
                true,
                _localization.GetLocalizedString(MessageLocalize.PasswordResetSuccessfully));
        }      
    }
}
