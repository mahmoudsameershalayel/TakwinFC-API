using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.TeamRepositories
{
    public class TeamRepository : RepositoryBase<Team>, ITeamRepository
    {
        public TeamRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public async Task<PagedList<Team>> GetAllTeamsAsync(TeamParameters parameters)
        {
            var query = FindAll()
                .Include(t => t.Branch)
                .Include(t => t.Coach)
                    .ThenInclude(c => c.User)
                .AsQueryable();

            if (parameters is null)
            {
                var list = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
                return PagedList<Team>.ToPagedList(list, 1, list.Count);
            }

            // Apply filters
            if (parameters.BranchId.HasValue)
            {
                query = query.Where(t => t.BranchId == parameters.BranchId.Value);
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == parameters.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Status))
            {
                query = query.Where(t => t.Status == parameters.Status);
            }

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(t => t.Name.Contains(parameters.SearchTerm));
            }

            var teams = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var totalCount = await query.CountAsync();
            return new PagedList<Team>(teams, totalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<Team?> GetTeamByIdAsync(int academyId, int id)
            => await FindByCondition(x => x.Id == id && x.AcademyId == academyId)
                .Include(t => t.Branch)
                .Include(t => t.Coach)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync();

        public async Task<Team?> GetTeamByIdWithDetailsAsync(int id)
            => await FindByCondition(x => x.Id == id)
                .Include(t => t.Branch)
                .Include(t => t.Coach)
                    .ThenInclude(c => c.User)
                .Include(t => t.TeamPlayers)
                .Include(t => t.TeamCoaches)
                .FirstOrDefaultAsync();

        public async Task<List<Team>> GetTeamsByBranchIdAsync(int branchId)
            => await FindByCondition(t => t.BranchId == branchId)
                .Include(t => t.Coach)
                    .ThenInclude(c => c.User)
                .OrderBy(t => t.Name)
                .ToListAsync();

        public async Task<bool> TeamExistsAsync(int id)
            => await FindByCondition(t => t.Id == id).AnyAsync();

        public async Task<bool> IsTeamNameUniqueAsync(int academyId, int? branchId, string name, int? excludeTeamId)
        {
            var query = FindByCondition(t =>
                t.AcademyId == academyId &&
                t.BranchId == branchId &&
                t.Name == name);

            if (excludeTeamId.HasValue)
            {
                query = query.Where(t => t.Id != excludeTeamId.Value);
            }

            return !await query.AnyAsync();
        }


        public async Task<int> GetCurrentTeamsByAcademyId(int academyId)
            => await FindByCondition(x => x.AcademyId == academyId).CountAsync();

        public void CreateTeam(Team team)
        {
            Create(team);
        }

        public void UpdateTeam(Team team)
        {
            Update(team);
        }

        public void DeleteTeam(Team team)
        {
            Delete(team);
        }
    }
}
