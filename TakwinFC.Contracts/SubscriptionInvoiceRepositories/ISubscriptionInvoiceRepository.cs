using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.SubscriptionInvoiceRepositories
{
    public interface ISubscriptionInvoiceRepository
    {
        Task<PagedList<SubscriptionInvoice>> GetInvoicesBySubscriptionIdAsync(int subscriptionId, RequestParameters parameters);
        Task<SubscriptionInvoice?> GetInvoiceByIdAsync(int id);
        void CreateInvoice(SubscriptionInvoice invoice);
    }
}
