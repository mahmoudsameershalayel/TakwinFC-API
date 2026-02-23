using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;

namespace TakwinFC.UseCases.SubscriptionCases.Queries.GetCurrentSubscriptionQuery
{
    public class GetCurrentSubscriptionQuery : IRequest<ResponseResult<SubscriptionDto>>
    {
        public int AcademyId { get; set; }
    }
}
