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

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetCurrentSubscriptionQuery
{
    public class GetCurrentSubscriptionHandler : IRequestHandler<GetCurrentSubscriptionQuery, ResponseResult<SubscriptionDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public GetCurrentSubscriptionHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<SubscriptionDto>> Handle(GetCurrentSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var subscription = await _repositoryManager.Subscription.GetCurrentSubscriptionByAcademyIdAsync(request.AcademyId);

            if (subscription == null)
            {
                return ResponseResult<SubscriptionDto>.GetResult(
                    ResultCodeStatus.NotFound,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.NotFound));
            }

            var dto = _mapper.Map<SubscriptionDto>(subscription);
            return ResponseResult<SubscriptionDto>.GetResult(
                ResultCodeStatus.Success,
                dto,
                _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
