using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Contracts.SubscriptionPlanRepositories;
using TakwinFC.Data.DBEntities;

namespace TakwinFC.Contracts.SubscriptionRepositories
{
    public class SubscriptionRepository : RepositoryBase<Subscription>, ISubscriptionRepository
    {
        public SubscriptionRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public void CreateSubscription(Subscription subscription)
            => Create(subscription);

        public async Task<Subscription?> GetCurrentSubscriptionByAcademyIdAsync(int academyId)
            => await FindByCondition(x => x.AcademyId == academyId).Include(p => p.SubscriptionPlan).FirstOrDefaultAsync();

        public async Task<Subscription?> GetSubscriptionByIdAsync(int id)
            => await FindByCondition(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<bool> SubscriptionExistsAsync(int id)
            => await FindByCondition(x => x.Id == id).AnyAsync();

        public void UpdateSubscription(Subscription subscription)
            => Update(subscription);
    }
}
