using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;

namespace TakwinFC.Contracts.TeamPlayerRepositories
{
    public class TeamPlayerRepository : RepositoryBase<TeamPlayer>, ITeamPlayerRepository
    {
        public TeamPlayerRepository(TakwinFCDbContext context)
            : base(context)
        {
        }

        public async Task<int> CountByTeamIdAsync(int teamId)
            => await FindByCondition(tp => tp.TeamId == teamId)
                .CountAsync();
    }
}