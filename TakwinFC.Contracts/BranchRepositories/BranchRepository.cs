using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.BranchRepositories
{
    public class BranchRepository : RepositoryBase<Branch>, IBranchRepository
    {
        public BranchRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public async Task<bool> BranchExists(int id)
            => await FindByCondition(a => a.Id == id).AnyAsync();

        public void CreateBranch(Branch branch)
            => Create(branch);

        public void DeleteBranch(Branch branch)
            => Delete(branch);

        public async Task<Branch> GeBranchByIdWithDetails(int id)
            => await FindByCondition(x => x.Id == id)
                .Include(a => a.Academy)
                .Include(a => a.Teams)
                .Include(a => a.TrainingSessions)
                .FirstOrDefaultAsync();


        public async Task<PagedList<Branch>> GetAllBranchesAsync(BranchParameters parameters)
        {
            var query = FindAll().AsQueryable();
            query = query.OrderByDescending(o => o.CreatedAt);

            if (parameters is null)
            {
                var list = await query.ToListAsync();
                return PagedList<Branch>.ToPagedList(list, 1, list.Count);
            }

            // Apply filters
            if (parameters.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == parameters.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(a =>
                    a.Name.Contains(parameters.SearchTerm) ||
                    (a.Name != null && a.Name.Contains(parameters.SearchTerm)));
            }

            var branches = await query
               .Skip((parameters.PageNumber - 1) * parameters.PageSize)
               .Take(parameters.PageSize)
               .ToListAsync();

            var totalCount = await query.CountAsync();
            return new PagedList<Branch>(branches, totalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<Branch> GetBranchById(int id)
            => await FindByCondition(x => x.Id == id)
                .FirstOrDefaultAsync();

        public void UpdateBranch(Branch branch)
            => Update(branch);
    }
}
