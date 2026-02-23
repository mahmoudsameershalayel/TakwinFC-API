using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;

namespace TakwinFC.UseCases.SubscriptionCases.Commands.CancelSubscriptionCommand
{
    public class CancelSubscriptionCommand : IRequest<ResponseResult<SubscriptionDto>>
    {
        public int AcademyId { get; set; }
    }
}
