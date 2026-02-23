using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;

namespace TakwinFC.UseCases.BranchCases.Queries.GetBranchByIdQuery
{
    public class GetBranchByIdQuery : IRequest<ResponseResult<BranchDto>>
    {
        public int BranchId { get; set; }
    }
}
