using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;
using TakwinFC.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.SubscriptionInvoiceRepositories
{
    public class SubscriptionInvoiceRepository : RepositoryBase<SubscriptionInvoice>, ISubscriptionInvoiceRepository
    {
        public SubscriptionInvoiceRepository(TakwinFCDbContext context) : base(context)
        {
        }

        public void CreateInvoice(SubscriptionInvoice invoice)
            => Create(invoice);

        public async Task<SubscriptionInvoice?> GetInvoiceByIdAsync(int id)
            => await FindByCondition(x => x.Id == id).Include(s => s.Subscription).ThenInclude(p => p.SubscriptionPlan).FirstOrDefaultAsync();

        public async Task<PagedList<SubscriptionInvoice>> GetInvoicesBySubscriptionIdAsync(int subscriptionId, RequestParameters parameters)
        {
            var query = FindByCondition(x => x.SubscriptionId == subscriptionId).AsQueryable();
            query = query.OrderByDescending(o => o.CreatedAt);

            if (parameters is null)
            {
                var list = await query.ToListAsync();
                return PagedList<SubscriptionInvoice>.ToPagedList(list, 1, list.Count);
            }

            var invoices = await query
               .Skip((parameters.PageNumber - 1) * parameters.PageSize)
               .Take(parameters.PageSize)
               .ToListAsync();

            return PagedList<SubscriptionInvoice>.ToPagedList(invoices, parameters.PageNumber, parameters.PageSize);
        }
    }
}