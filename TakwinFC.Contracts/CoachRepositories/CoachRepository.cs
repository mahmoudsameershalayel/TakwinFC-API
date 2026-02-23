using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;

namespace TakwinFC.Contracts.CoachRepositories
{
    public class CoachRepository : RepositoryBase<Coach>, ICoachRepository
    {
        public CoachRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public async Task<Coach?> GetCoachById(int id)
            => await FindByCondition(x => x.Id == id).Include(a => a.User).FirstOrDefaultAsync();

        public async Task<int> GetCurrentCoachesByAcademyId(int academyId)
            => await FindByCondition(x => x.AcademyId == academyId).CountAsync();
    }
}
