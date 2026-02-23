using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.SubscriptionCases.Commands.ToggleAutoRenewalCommand
{
    public class ToggleAutoRenewalValidator : AbstractValidator<ToggleAutoRenewalCommand>
    {
        private readonly LocalizationService _localizationService;

        public ToggleAutoRenewalValidator(LocalizationService localizationService)
        {
            _localizationService = localizationService;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Request data is required.");
        }
    }
}
