using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.BranchCases.Queries.GetAllBranchesQuery
{
    public class GetAllBranchesQuery : IRequest<ResponseResult<PagedResponse<BranchDto>>>
    {
        public BranchParameters? Parameters { get; set; }
    }
}
