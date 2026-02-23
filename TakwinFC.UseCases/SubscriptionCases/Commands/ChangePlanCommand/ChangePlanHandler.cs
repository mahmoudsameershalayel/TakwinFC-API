using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.SubscriptionCases.Commands.ChangePlanCommand
{
    public class ChangePlanHandler : IRequestHandler<ChangePlanCommand, ResponseResult<SubscriptionDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public ChangePlanHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<SubscriptionDto>> Handle(ChangePlanCommand request, CancellationToken cancellationToken)
        {
            var subscription = await _repositoryManager.Subscription.GetCurrentSubscriptionByAcademyIdAsync(request.AcademyId);

            if (subscription == null)
            {
                return ResponseResult<SubscriptionDto>.GetResult(
                    ResultCodeStatus.NotFound,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.NotFound));
            }

            var newPlan = await _repositoryManager.SubscriptionPlan.GetPlanByIdAsync(request.Dto.NewPlanId);
            if (newPlan == null)
            {
                return ResponseResult<SubscriptionDto>.GetResult(
                    ResultCodeStatus.NotFound,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.NotFound));
            }

            // Validate usage against new plan limits (check for downgrade)
            var currentPlayers = await _repositoryManager.Player
                .FindByCondition(p => p.AcademyId == request.AcademyId)
                .CountAsync(cancellationToken);

            var currentTeams = await _repositoryManager.Team.GetCurrentTeamsByAcademyId(request.AcademyId);

            var currentCoaches = await _repositoryManager.Coach.GetCurrentCoachesByAcademyId(request.AcademyId);

            if ((newPlan.MaxPlayers > 0 && currentPlayers > newPlan.MaxPlayers) ||
                (newPlan.MaxTeams > 0 && currentTeams > newPlan.MaxTeams) ||
                (newPlan.MaxCoaches > 0 && currentCoaches > newPlan.MaxCoaches))
            {
                return ResponseResult<SubscriptionDto>.GetResult(
                    ResultCodeStatus.BadRequest,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.DowngradeFailed));
            }

            // Update subscription plan
            subscription.SubscriptionPlanId = newPlan.Id;
            subscription.SubscriptionPlan = newPlan;
            _repositoryManager.Subscription.UpdateSubscription(subscription);
            await _repositoryManager.SaveAsync();

            var dto = _mapper.Map<SubscriptionDto>(subscription);
            return ResponseResult<SubscriptionDto>.GetResult(
                ResultCodeStatus.Success,
                dto,
                _localization.GetLocalizedString(MessageLocalize.PlanChanged));
        }
    }
}
