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
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.UseCases.BranchCases.Queries.GetAllBranchesQuery
{
    public class GetAllBranchesHandler : IRequestHandler<GetAllBranchesQuery, ResponseResult<PagedResponse<BranchDto>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly LocalizationService _localization;

        public GetAllBranchesHandler(
            IRepositoryManager repositoryManager,
            IMapper mapper,
            LocalizationService localization)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
            _localization = localization;
        }

        public async Task<ResponseResult<PagedResponse<BranchDto>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
        {
            var branches = await _repositoryManager.Branch.GetAllBranchesAsync(request.Parameters);
            var dtos = _mapper.Map<List<BranchDto>>(branches);


            var response = new PagedResponse<BranchDto>
            {
                Items = dtos,
                MetaData = new MetaData
                {
                    TotalCount = branches.MetaData.TotalCount,
                    PageSize = branches.MetaData.PageSize,
                    CurrentPage = branches.MetaData.CurrentPage,
                    TotalPages = branches.MetaData.TotalPages
                }
            };

            return ResponseResult<PagedResponse<BranchDto>>.GetResult(
                ResultCodeStatus.Success,
                response,
                _localization.GetLocalizedString(MessageLocalize.Success));
        }
    }
}
