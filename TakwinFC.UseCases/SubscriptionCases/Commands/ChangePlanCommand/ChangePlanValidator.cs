using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.SubscriptionCases.Commands.ChangePlanCommand
{
    public class ChangePlanValidator : AbstractValidator<ChangePlanCommand>
    {
        private readonly LocalizationService _localizationService;

        public ChangePlanValidator(LocalizationService localizationService)
        {
            _localizationService = localizationService;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Request data is required.");

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto!.NewPlanId)
                    .GreaterThan(0).WithMessage(_localizationService.GetLocalizedString(MessageLocalize.PlanIdRequired));
            });
        }
    }
}
