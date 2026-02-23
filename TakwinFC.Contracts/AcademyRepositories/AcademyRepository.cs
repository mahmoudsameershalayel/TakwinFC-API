using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.AcademyRepositories
{
    public class AcademyRepository : RepositoryBase<Academy>, IAcademyRepository
    {
        public AcademyRepository(TakwinFCDbContext context) : base(context)
        {
        }
        public void CreateAcademy(Academy academy)
            => Create(academy);

        public void DeleteAcademy(Academy academy)
            => Delete(academy);

        public async Task<PagedList<Academy>> GetAllAcademiesAsync(AcademyParameters parameters)
        {
            var query = FindAll().AsQueryable();
            query = query.OrderByDescending(o => o.CreatedAt);

            if (parameters is null)
            {
                var list = await query.ToListAsync();
                return PagedList<Academy>.ToPagedList(list, 1, list.Count);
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
                    (a.Email != null && a.Email.Contains(parameters.SearchTerm)) ||
                    (a.Phone != null && a.Phone.Contains(parameters.SearchTerm)));
            }

            var academies = await query
               .Skip((parameters.PageNumber - 1) * parameters.PageSize)
               .Take(parameters.PageSize)
               .ToListAsync();

            return PagedList<Academy>.ToPagedList(academies, parameters.PageNumber, parameters.PageSize);
        }

        public async Task<Academy> GetAcademyById(int id)
            => await FindByCondition(x => x.Id == id)
                .Include(a => a.Subscription)
                .FirstOrDefaultAsync();

        public async Task<Academy> GetAcademyByIdWithDetails(int id)
            => await FindByCondition(x => x.Id == id)
                .Include(a => a.Subscription)
                .Include(a => a.Branches)
                .Include(a => a.Teams)
                .Include(a => a.Players)
                .Include(a => a.Coaches)
                .FirstOrDefaultAsync();

        public void UpdateAcademy(Academy academy)
            => Update(academy);

        public async Task<bool> AcademyExists(int id)
            => await FindByCondition(a => a.Id == id).AnyAsync();
    }
}
