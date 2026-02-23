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

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetUsageStatisticsQuery
{
    public class GetUsageStatisticsHandler : IRequestHandler<GetUsageStatisticsQuery, ResponseResult<UsageStatisticsDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly LocalizationService _localization;

        public GetUsageStatisticsHandler(
            IRepositoryManager repositoryManager,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _localization = localization;
        }

        public async Task<ResponseResult<UsageStatisticsDto>> Handle(GetUsageStatisticsQuery request, CancellationToken cancellationToken)
        {
            var subscription = await _repositoryManager.Subscription.GetCurrentSubscriptionByAcademyIdAsync(request.AcademyId);

            if (subscription == null)
            {
                return ResponseResult<UsageStatisticsDto>.GetResult(
                    ResultCodeStatus.NotFound,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.NotFound));
            }

            var currentPlayers = await _repositoryManager.Player
                .FindByCondition(p => p.AcademyId == request.AcademyId)
                .CountAsync(cancellationToken);

            var currentTeams = await _repositoryManager.Team.GetCurrentTeamsByAcademyId(request.AcademyId);

            var currentCoaches = await _repositoryManager.Coach.GetCurrentCoachesByAcademyId(request.AcademyId);

            var plan = subscription.SubscriptionPlan;

            var usageDto = new UsageStatisticsDto
            {
                CurrentPlayers = currentPlayers,
                MaxPlayers = plan?.MaxPlayers == 0 ? "unlimited" : (object)(plan?.MaxPlayers ?? 0),
                CurrentTeams = currentTeams,
                MaxTeams = plan?.MaxTeams == 0 ? "unlimited" : (object)(plan?.MaxTeams ?? 0),
                CurrentCoaches = currentCoaches,
                MaxCoaches = plan?.MaxCoaches == 0 ? "unlimited" : (object)(plan?.MaxCoaches ?? 0),
                StorageUsed = "0GB",
                StorageLimit = plan?.StorageGB == 0 ? "unlimited" : $"{plan?.StorageGB ?? 0}GB"
            };

            return ResponseResult<UsageStatisticsDto>.GetResult(
                ResultCodeStatus.Success,
                usageDto,
                _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
