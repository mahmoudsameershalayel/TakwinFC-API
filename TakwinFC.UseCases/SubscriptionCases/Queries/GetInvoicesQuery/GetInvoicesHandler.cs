using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;
using TakwinFC.Infrastructure.Extensions;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetInvoicesQuery
{
    public class GetInvoicesHandler : IRequestHandler<GetInvoicesQuery, ResponseResult<PagedResponse<SubscriptionInvoiceDto>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public GetInvoicesHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<PagedResponse<SubscriptionInvoiceDto>>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
        {
            var subscription = await _repositoryManager.Subscription.GetCurrentSubscriptionByAcademyIdAsync(request.AcademyId);

            if (subscription == null)
            {
                return ResponseResult<PagedResponse<SubscriptionInvoiceDto>>.GetResult(
                    ResultCodeStatus.NotFound,
                    null,
                    _localization.GetLocalizedString(MessageLocalize.NotFound));
            }

            var invoices = await _repositoryManager.SubscriptionInvoice
                .GetInvoicesBySubscriptionIdAsync(subscription.Id, request.Parameters);

            var dtos = _mapper.Map<List<SubscriptionInvoiceDto>>(invoices);
            var response = new PagedResponse<SubscriptionInvoiceDto>
            {
                Items = dtos,
                MetaData = new MetaData
                {
                    TotalCount = invoices.MetaData.TotalCount,
                    PageSize = invoices.MetaData.PageSize,
                    CurrentPage = invoices.MetaData.CurrentPage,
                    TotalPages = invoices.MetaData.TotalPages
                }
            };

            return ResponseResult<PagedResponse<SubscriptionInvoiceDto>>.GetResult(
                ResultCodeStatus.Success,
                response,
                _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
