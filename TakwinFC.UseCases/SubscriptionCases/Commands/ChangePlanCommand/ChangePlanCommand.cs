using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;

namespace TakwinFC.UseCases.SubscriptionCases.Commands.ChangePlanCommand
{
    public class ChangePlanCommand : IRequest<ResponseResult<SubscriptionDto>>
    {
        public int AcademyId { get; set; }
        public ChangePlanRequestDto Dto { get; set; } = new();
    }
}
