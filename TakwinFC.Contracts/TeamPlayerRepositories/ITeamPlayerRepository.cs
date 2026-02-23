using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Contracts.TeamPlayerRepositories
{
    public interface ITeamPlayerRepository
    {
        Task<int> CountByTeamIdAsync(int teamId);
    }
}
