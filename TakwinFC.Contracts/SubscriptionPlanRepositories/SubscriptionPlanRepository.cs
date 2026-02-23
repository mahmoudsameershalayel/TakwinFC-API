using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Contracts.SubscriptionInvoiceRepositories;
using TakwinFC.Data.DBEntities;
using TakwinFC.Data.Enums;

namespace TakwinFC.Contracts.SubscriptionPlanRepositories
{
    public class SubscriptionPlanRepository : RepositoryBase<SubscriptionPlan>, ISubscriptionPlanRepository
    {
        public SubscriptionPlanRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public async Task<List<SubscriptionPlan>> GetAllActivePlansAsync()
            => await FindAll().ToListAsync();

        public async Task<SubscriptionPlan?> GetPlanByIdAsync(int id)
            => await FindByCondition(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<SubscriptionPlan?> GetPlanByTypeAsync(SubscriptionPlanType type)
            => await FindByCondition(x => x.Type == type).FirstOrDefaultAsync();
    }
}
