using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using TakwinFC.Data.Enums;

namespace TakwinFC.Contracts.SubscriptionPlanRepositories
{
    public interface ISubscriptionPlanRepository
    {
        Task<List<SubscriptionPlan>> GetAllActivePlansAsync();
        Task<SubscriptionPlan?> GetPlanByIdAsync(int id);
        Task<SubscriptionPlan?> GetPlanByTypeAsync(SubscriptionPlanType type);
    }
}
