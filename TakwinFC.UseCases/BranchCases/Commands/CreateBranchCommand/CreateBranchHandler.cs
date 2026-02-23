using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using TakwinFC.Contracts;
using TakwinFC.Data.DBEntities;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.BranchCases.Commands.CreateBranchCommand
{
    public class CreateBranchHandler : IRequestHandler<CreateBranchCommand, ResponseResult<BranchDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public CreateBranchHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<BranchDto>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = _mapper.Map<Branch>(request.Dto); 
            branch.AcademyId = request.AcademyId;
            _repositoryManager.Branch.CreateBranch(branch);
            await _repositoryManager.SaveAsync();

            var dto = _mapper.Map<BranchDto>(branch);
            return ResponseResult<BranchDto>.GetResult(ResultCodeStatus.Success, dto, _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}