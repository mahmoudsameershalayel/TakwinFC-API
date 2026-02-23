using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetInvoicesQuery
{
    public class GetInvoicesQuery : IRequest<ResponseResult<PagedResponse<SubscriptionInvoiceDto>>>
    {
        public int AcademyId { get; set; }
        public RequestParameters Parameters { get; set; } = new();
    }
}
