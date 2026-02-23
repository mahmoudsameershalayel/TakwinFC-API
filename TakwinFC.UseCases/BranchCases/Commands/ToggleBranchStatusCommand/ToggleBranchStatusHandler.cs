using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.BranchCases.Commands.ToggleBranchStatusCommand
{
    public class ToggleBranchStatusHandler : IRequestHandler<ToggleBranchStatusCommand, ResponseResult<BranchDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public ToggleBranchStatusHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<BranchDto>> Handle(ToggleBranchStatusCommand request, CancellationToken cancellationToken)
        {
            var branch = await _repositoryManager.Branch.GetBranchById(request.BranchId);
            if (branch is null)
                return ResponseResult<BranchDto>.GetResult(ResultCodeStatus.NotFound, null, _localization.GetLocalizedString(MessageLocalize.BadRequestNotFound));

            branch.IsActive = !branch.IsActive;
            _repositoryManager.Branch.UpdateBranch(branch);
            await _repositoryManager.SaveAsync();

            var dto = _mapper.Map<BranchDto>(branch);
            return ResponseResult<BranchDto>.GetResult(ResultCodeStatus.Success, dto, _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}