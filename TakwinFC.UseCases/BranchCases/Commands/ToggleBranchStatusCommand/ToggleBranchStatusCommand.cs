using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;

namespace TakwinFC.UseCases.BranchCases.Commands.ToggleBranchStatusCommand
{
    public class ToggleBranchStatusCommand : IRequest<ResponseResult<BranchDto>>
    {
        public required int BranchId { get; set; }
    }
}
