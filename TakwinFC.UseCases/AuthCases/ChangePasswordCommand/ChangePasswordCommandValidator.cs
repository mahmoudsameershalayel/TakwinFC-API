using FluentValidation;
using System.Text.RegularExpressions;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.ChangePasswordCommand
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        private readonly LocalizationService _localizationService;

        public ChangePasswordCommandValidator(LocalizationService localizationService)
        {
            _localizationService = localizationService;

            RuleFor(x => x.Dto.OldPassword)
                .NotEmpty()
                .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.OldPasswordRequired));

            RuleFor(x => x.Dto.NewPassword)
                .NotEmpty()
                .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.NewPasswordRequired))
                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters long")
                .Must(password => Regex.IsMatch(password ?? "", @"\d"))
                .WithMessage("Password must contain at least one digit")
                .Must(password => Regex.IsMatch(password ?? "", @"[!@#$%^&*(),.?\"":{}|<>]"))
                .WithMessage("Password must contain at least one special character");

            RuleFor(x => x.Dto.ConfirmPassword)
                .NotEmpty()
                .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.ConfirmPasswordRequired))
                .Equal(x => x.Dto.NewPassword)
                .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PasswordsDoNotMatch));

            RuleFor(x => x.Dto)
                .Must(dto => dto.NewPassword != dto.OldPassword)
                .WithMessage(_localizationService.GetLocalizedString(MessageLocalize.NewPasswordSameAsOld));
        }
    }
}
