using AutoMapper;
using MediatR;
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

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetAvailablePlansQuery
{
    public class GetAvailablePlansHandler : IRequestHandler<GetAvailablePlansQuery, ResponseResult<List<SubscriptionPlanDto>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public GetAvailablePlansHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<List<SubscriptionPlanDto>>> Handle(GetAvailablePlansQuery request, CancellationToken cancellationToken)
        {
            var plans = await _repositoryManager.SubscriptionPlan.GetAllActivePlansAsync();
            var dtos = _mapper.Map<List<SubscriptionPlanDto>>(plans);

            return ResponseResult<List<SubscriptionPlanDto>>.GetResult(
                ResultCodeStatus.Success,
                dtos,
                _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
