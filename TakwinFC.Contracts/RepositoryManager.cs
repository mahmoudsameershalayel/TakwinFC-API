using Takwin.Infrastructure.Data;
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
    public class RepositoryManager : IRepositoryManager
    {
        private readonly TakwinFCDbContext _context;
        private IAcademyRepository? _academyRepository;
        private IPlayerRepository? _playerRepository;
        private IPlayerGuardianRepository? _playerGuardianRepository;
        private ICoachRepository? _coachRepository;
        private ITeamRepository? _teamRepository;
        private ITeamPlayerRepository? _teamPlayerRepository;
        private IBranchRepository? _branchRepository;
        // Subscribtion
        private ISubscriptionPlanRepository? _subscriptionPlanRepository;
        private ISubscriptionRepository? _subscriptionRepository;
        private ISubscriptionInvoiceRepository? _subscriptionInvoiceRepository;

        public RepositoryManager(TakwinFCDbContext context)
        {
            _context = context;
        }

        public IAcademyRepository Academy
        {
            get
            {
                _academyRepository ??= new AcademyRepository(_context);
                return _academyRepository;
            }
        }

        public IPlayerRepository Player
        {
            get
            {
                _playerRepository ??= new PlayerRepository(_context);
                return _playerRepository;
            }
        }

        public IPlayerGuardianRepository PlayerGuardian
        {
            get
            {
                _playerGuardianRepository ??= new PlayerGuardianRepository(_context);
                return _playerGuardianRepository;
            }
        }

        public ICoachRepository Coach
        {
            get
            {
                _coachRepository ??= new CoachRepository(_context);
                return _coachRepository;
            }
        }

        public ITeamRepository Team
        {
            get
            {
                _teamRepository ??= new TeamRepository(_context);
                return _teamRepository;
            }
        }
        public ITeamPlayerRepository TeamPlayer
        {
            get
            {
                _teamPlayerRepository ??= new TeamPlayerRepository(_context);
                return _teamPlayerRepository;
            }
        }

        public IBranchRepository Branch
        {
            get
            {
                _branchRepository ??= new BranchRepository(_context);
                return _branchRepository;
            }
        }

        public ISubscriptionPlanRepository SubscriptionPlan
        {
            get
            {
                _subscriptionPlanRepository ??= new SubscriptionPlanRepository(_context);
                return _subscriptionPlanRepository;
            }
        }
        public ISubscriptionRepository Subscription
        {
            get
            {
                _subscriptionRepository ??= new SubscriptionRepository(_context);
                return _subscriptionRepository;
            }
        }

        public ISubscriptionInvoiceRepository SubscriptionInvoice
        {
            get
            {
                _subscriptionInvoiceRepository ??= new SubscriptionInvoiceRepository(_context);
                return _subscriptionInvoiceRepository;
            }
        }

        public Task SaveAsync() => _context.SaveChangesAsync();
    }
}
