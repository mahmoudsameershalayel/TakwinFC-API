using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.DBEntities;

namespace TakwinFC.Contracts.SubscriptionRepositories
{
    public interface ISubscriptionRepository
    {
        Task<Subscription?> GetCurrentSubscriptionByAcademyIdAsync(int academyId);
        Task<Subscription?> GetSubscriptionByIdAsync(int id);
        Task<bool> SubscriptionExistsAsync(int id);
        void CreateSubscription(Subscription subscription);
        void UpdateSubscription(Subscription subscription);
    }
}
