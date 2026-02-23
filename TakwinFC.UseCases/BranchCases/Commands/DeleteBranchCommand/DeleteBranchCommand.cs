using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;

namespace TakwinFC.UseCases.BranchCases.Commands.DeleteBranchCommand
{
    public class DeleteBranchCommand : IRequest<ResponseResult<bool>>
    {
        public int BranchId { get; set; }
    }
}
