using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.RegisterUserCommand
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        private readonly LocalizationService _localizationService;

        public RegisterUserCommandValidator(LocalizationService localizationService)
        {
            _localizationService = localizationService;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Request data is required.");

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto!.FullName)
                    .NotEmpty().WithMessage(_localizationService.GetLocalizedString(MessageLocalize.FullNameRequired))
                    .Length(3, 100).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.FullNameLength));

                RuleFor(x => x.Dto!.Email)
                    .NotEmpty().WithMessage(_localizationService.GetLocalizedString(MessageLocalize.EmailRequired))
                    .EmailAddress().WithMessage(_localizationService.GetLocalizedString(MessageLocalize.EmailInvalid))
                    .MaximumLength(256);

                RuleFor(x => x.Dto!.PhoneNumber)
                    .NotEmpty().WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PhoneRequired))
                    .Must(BeValidEgyptianPhoneNumber)
                    .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PhoneInvalidEgyptian));

                RuleFor(x => x.Dto!.Password)
                    .NotEmpty().WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordRequired))
                    .MinimumLength(8).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordMinLength))
                    .Must(HaveUppercase).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordUppercase))
                    .Must(HaveDigit).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordDigit))
                    .Must(HaveSpecialCharacter).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordSpecialChar));

                RuleFor(x => x.Dto!.ConfirmPassword)
                    .NotEmpty().WithMessage("Please confirm your password.")
                    .Equal(x => x.Dto!.Password).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordsNotMatch));

                RuleFor(x => x.Dto!.AcceptTerms)
                    .Equal(true).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.TermsNotAccepted));
            });
        }

        private bool BeValidEgyptianPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var cleanedNumber = Regex.Replace(phoneNumber, @"[\s\-\(\)\+]", "");
            var egyptianMobilePattern = @"^(0020|20)?(10|11|12|15)\d{8}$|^0(10|11|12|15)\d{8}$";

            return Regex.IsMatch(cleanedNumber, egyptianMobilePattern);
        }

        private bool HaveUppercase(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Any(char.IsUpper);
        }

        private bool HaveDigit(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Any(char.IsDigit);
        }

        private bool HaveSpecialCharacter(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            var specialCharacters = @"!@#$%^&*()_+-=[]{}|;':"",./<>?`~";
            return password.Any(c => specialCharacters.Contains(c));
        }
    }

}
