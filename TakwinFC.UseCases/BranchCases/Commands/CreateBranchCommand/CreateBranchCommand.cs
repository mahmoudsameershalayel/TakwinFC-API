using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;

namespace TakwinFC.UseCases.BranchCases.Commands.CreateBranchCommand
{
    public class CreateBranchCommand : IRequest<ResponseResult<BranchDto>>
    {
        public required int AcademyId { get; set; }
        public BranchForCreateUpdateDto Dto { get; set; }
    }
}