using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Takwin.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.BranchRepositories
{
    public interface IBranchRepository
    {
        Task<PagedList<Branch>> GetAllBranchesAsync(BranchParameters parameters);
        Task<Branch> GetBranchById(int id);
        Task<Branch> GeBranchByIdWithDetails(int id);
        Task<bool> BranchExists(int id);
        void CreateBranch(Branch branch);
        void DeleteBranch(Branch branch);
        void UpdateBranch(Branch branch);
    }
}
