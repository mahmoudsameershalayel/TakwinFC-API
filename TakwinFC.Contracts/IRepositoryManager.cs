using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Contracts.AcademyRepositories;
using TakwinFC.Contracts.BranchRepositories;
using TakwinFC.Contracts.CoachRepositories;
using TakwinFC.Contracts.PlayerRepositories;
using TakwinFC.Contracts.SubscriptionInvoiceRepositories;
using TakwinFC.Contracts.SubscriptionPlanRepositories;
using TakwinFC.Contracts.SubscriptionRepositories;
using TakwinFC.Contracts.TeamPlayerRepositories;
using TakwinFC.Contracts.TeamRepositories;

namespace TakwinFC.Contracts
{
    public interface IRepositoryManager
    {
        IAcademyRepository Academy { get; }
        IPlayerRepository Player { get; }
        IPlayerGuardianRepository PlayerGuardian { get; }
        ICoachRepository Coach { get; }
        ITeamRepository Team { get; }
        ITeamPlayerRepository TeamPlayer { get; }
        IBranchRepository Branch { get; }

        // Subscribtion
        ISubscriptionPlanRepository SubscriptionPlan { get; }
        ISubscriptionRepository Subscription { get; }
        ISubscriptionInvoiceRepository SubscriptionInvoice { get; }
        Task SaveAsync();
    }
}
