using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.PlayerRepositories
{
    public class PlayerRepository : RepositoryBase<Player>, IPlayerRepository
    {
        public PlayerRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public async Task<PagedList<Player>> GetAllPlayersAsync(int academyId, PlayerParameters parameters)
        {
            var query = FindByCondition(c => c.AcademyId == academyId)
                .Include(p => p.Academy)
                .Include(p => p.Guardians)
                .Include(p => p.TeamPlayers)
                    .ThenInclude(tp => tp.Team)
                .AsQueryable();

            if (parameters is null)
            {
                var list = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
                return PagedList<Player>.ToPagedList(list, 1, list.Count);
            }

            // Apply AcademyId filter (security - required)
            if (parameters.AcademyId.HasValue)
            {
                query = query.Where(p => p.AcademyId == parameters.AcademyId.Value);
            }

            // Apply BranchId filter via TeamPlayers relationship
            if (parameters.BranchId.HasValue)
            {
                query = query.Where(p => p.TeamPlayers.Any(tp => tp.Team.BranchId == parameters.BranchId.Value));
            }

            // Apply TeamId filter
            if (parameters.TeamId.HasValue)
            {
                query = query.Where(p => p.TeamPlayers.Any(tp => tp.TeamId == parameters.TeamId.Value));
            }

            // Apply age range filters
            if (parameters.MinAge.HasValue)
            {
                var maxDateOfBirth = DateTime.UtcNow.AddYears(-parameters.MinAge.Value);
                query = query.Where(p => p.DateOfBirth <= maxDateOfBirth);
            }

            if (parameters.MaxAge.HasValue)
            {
                var minDateOfBirth = DateTime.UtcNow.AddYears(-parameters.MaxAge.Value - 1);
                query = query.Where(p => p.DateOfBirth >= minDateOfBirth);
            }

            // Apply Gender filter
            if (parameters.Gender.HasValue)
            {
                query = query.Where(p => p.Gender == parameters.Gender);
            }

            // Apply IsActive filter
            if (parameters.IsActive.HasValue)
            {
                query = query.Where(p => p.IsActive == parameters.IsActive.Value);
            }

            // Apply Status filter
            if (!string.IsNullOrWhiteSpace(parameters.Status))
            {
                query = query.Where(p => p.Status == parameters.Status);
            }

            // Apply Position filter
            if (parameters.Position.HasValue)
            {
                query = query.Where(p => p.PrimaryPosition == parameters.Position || p.SecondaryPosition == parameters.Position);
            }

            // Apply SearchTerm filter
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.Trim();
                query = query.Where(p =>
                    p.FirstName.Contains(searchTerm) ||
                    p.LastName.Contains(searchTerm) ||
                    p.FirstNameArabic.Contains(searchTerm) ||
                    p.LastNameArabic.Contains(searchTerm) ||
                    p.NationalId.Contains(searchTerm));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination and ordering
            var players = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedList<Player>(players, totalCount, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<Player?> GetPlayerByIdAsync(int id)
            => await FindByCondition(p => p.Id == id)
                .Include(p => p.Academy)
                .Include(p => p.Guardians)
                .Include(p => p.TeamPlayers)
                    .ThenInclude(tp => tp.Team)
                .FirstOrDefaultAsync();

        public async Task<Player?> GetPlayerByIdWithDetailsAsync(int id)
            => await FindByCondition(p => p.Id == id)
                .Include(p => p.Academy)
                .Include(p => p.Guardians)
                .Include(p => p.TeamPlayers)
                    .ThenInclude(tp => tp.Team)
                        .ThenInclude(t => t.Branch)
                .Include(p => p.Documents.Where(d => d.PlayerId == id))
                .FirstOrDefaultAsync();

        public async Task<List<Player>> GetPlayersByTeamIdAsync(int teamId)
            => await FindByCondition(p => p.TeamPlayers.Any(tp => tp.TeamId == teamId))
                .Include(p => p.Guardians)
                .OrderBy(p => p.LastName)
                .ToListAsync();

        public async Task<List<Player>> GetPlayersByBranchIdAsync(int branchId)
            => await FindByCondition(p => p.TeamPlayers.Any(tp => tp.Team.BranchId == branchId))
                .Include(p => p.TeamPlayers)
                    .ThenInclude(tp => tp.Team)
                .OrderBy(p => p.LastName)
                .ToListAsync();

        public async Task<bool> PlayerExistsAsync(int id)
            => await FindByCondition(p => p.Id == id).AnyAsync();

        public async Task<bool> IsNationalIdUniqueAsync(string nationalId, int academyId, int? excludePlayerId)
        {
            var query = FindByCondition(p =>
                p.AcademyId == academyId &&
                p.NationalId == nationalId);

            if (excludePlayerId.HasValue)
            {
                query = query.Where(p => p.Id != excludePlayerId.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<int> GetCurrentPlayersByAcademyIdAsync(int academyId)
            => await FindByCondition(p => p.AcademyId == academyId && p.IsActive).CountAsync();

        public void CreatePlayer(Player player)
        {
            Create(player);
        }

        public void UpdatePlayer(Player player)
        {
            Update(player);
        }

        public void DeletePlayer(Player player)
        {
            Delete(player);
        }
    }
}
