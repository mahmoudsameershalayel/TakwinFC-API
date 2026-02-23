using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Contracts;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.BranchCases.Commands.DeleteBranchCommand
{
    public class DeleteBranchHandler : IRequestHandler<DeleteBranchCommand, ResponseResult<bool>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly LocalizationService _localization;

        public DeleteBranchHandler(
            IRepositoryManager repositoryManager,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _localization = localization;
        }

        public async Task<ResponseResult<bool>> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _repositoryManager.Branch.GetBranchById(request.BranchId);
            if (branch is null)
                return ResponseResult<bool>.GetResult(ResultCodeStatus.NotFound, false, _localization.GetLocalizedString(MessageLocalize.BadRequestNotFound));

            _repositoryManager.Branch.DeleteBranch(branch);
            await _repositoryManager.SaveAsync();

            return ResponseResult<bool>.GetResult(ResultCodeStatus.Success, true, _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
