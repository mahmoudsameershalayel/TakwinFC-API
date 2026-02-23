using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Contracts;
using TakwinFC.Data.DBEntities;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.RegisterUserCommand
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ResponseResult<RegisterResponseDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepositoryManager _repositoryManager;
        private readonly IEmailService _emailService;
        private readonly LocalizationService _localizationService;
        private readonly ILogger<RegisterUserHandler> _logger;
        private readonly IConfiguration _configuration;

        public RegisterUserHandler(
            IConfiguration configuration,
            UserManager<ApplicationUser> userManager,
            IRepositoryManager repositoryManager,
            IEmailService emailService,
            LocalizationService localizationService,
            ILogger<RegisterUserHandler> logger)
        {
            _userManager = userManager;
            _repositoryManager = repositoryManager;
            _emailService = emailService;
            _localizationService = localizationService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResponseResult<RegisterResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto!;

                // Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    return ResponseResult<RegisterResponseDto>.BadRequest(
                        _localizationService.GetLocalizedString(MessageLocalize.EmailAlreadyExists));
                }

                // Parse full name
                var nameParts = dto.FullName.Trim().Split(' ', 2);
                var firstName = nameParts[0];
                var lastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;

                // Handle academy
                int? academyId = null;
                if (!string.IsNullOrEmpty(dto.AcademyName))
                {
                    // Create new academy
                    var academy = new Academy
                    {
                        Name = dto.AcademyName,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    _repositoryManager.Academy.CreateAcademy(academy);
                    await _repositoryManager.SaveAsync();
                    academyId = academy.Id;
                }

                // Create user
                var user = new ApplicationUser
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = NormalizePhoneNumber(dto.PhoneNumber),
                    AcademyId = academyId,
                    IsActive = true,
                    EmailConfirmed = false,
                    NeedsProfileCompletion = academyId.HasValue,
                    ProfileCompletionStep = 0,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, dto.Password);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return ResponseResult<RegisterResponseDto>.BadRequest(errors);
                }

                // Assign Academy Admin role
                await _userManager.AddToRoleAsync(user, UserRole.AcademyAdmin.ToString());



                // Auto subscribe academy to Free plan (only if academy exists)
                if (academyId.HasValue)
                {
                    // Get Free plan
                    var freePlan = await _repositoryManager.SubscriptionPlan
                        .GetPlanByTypeAsync(SubscriptionPlanType.Free);

                    if (freePlan == null)
                        return ResponseResult<RegisterResponseDto>.BadRequest("Free plan is not seeded.");

                    var now = DateTime.UtcNow;

                    var subscription = new Subscription
                    {
                        AcademyId = academyId.Value,
                        SubscriptionPlanId = freePlan.Id,

                        Status = SubscriptionStatus.Active,          
                        StartDate = now,
                        EndDate = now.AddMonths(1),                  

                        AutoRenew = true,                           
                        BillingCycle = BillingCycle.Monthly,       
                        GracePeriodEndsAt = now.AddDays(7),         
                        CreatedAt = now
                    };

                    _repositoryManager.Subscription.CreateSubscription(subscription);
                    await _repositoryManager.SaveAsync();
                }

                // Generate email verification token
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                // Send verification email
                var frontendUrl = _configuration["Frontend:Url"];
                var verificationLink = $"{frontendUrl}/verify-email?userId={user.Id}&token={encodedToken}";
                await _emailService.SendEmailVerificationAsync(user.Email, user.FirstName, verificationLink);

                _logger.LogInformation("User {Email} registered successfully. Verification email sent.", user.Email);

                var responseData = new RegisterResponseDto
                {
                    UserId = user.Id,
                    Email = user.Email,
                    RequiresEmailVerification = true
                };

                return ResponseResult<RegisterResponseDto>.GetResult(
                    ResultCodeStatus.Created,
                    responseData,
                    _localizationService.GetLocalizedString(MessageLocalize.RegisterSuccess));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for {Email}", request.Dto?.Email);
                return ResponseResult<RegisterResponseDto>.BadRequest(
                    _localizationService.GetLocalizedString(MessageLocalize.UnexpectedError));
            }
        }

        private string NormalizePhoneNumber(string phoneNumber)
        {
            var digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());

            if (digitsOnly.StartsWith("20"))
                digitsOnly = "0" + digitsOnly.Substring(2);
            else if (digitsOnly.StartsWith("0020"))
                digitsOnly = "0" + digitsOnly.Substring(4);
            else if (!digitsOnly.StartsWith("0"))
                digitsOnly = "0" + digitsOnly;

            return digitsOnly;
        }
    }

}
