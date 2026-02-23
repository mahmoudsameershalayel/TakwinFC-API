using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Takwin.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.TeamRepositories
{
    public interface ITeamRepository
    {
        Task<PagedList<Team>> GetAllTeamsAsync(TeamParameters parameters);
        Task<Team?> GetTeamByIdAsync(int academyId , int id);
        Task<Team?> GetTeamByIdWithDetailsAsync(int id);
        Task<List<Team>> GetTeamsByBranchIdAsync(int branchId);
        Task<bool> TeamExistsAsync(int id);
        Task<bool> IsTeamNameUniqueAsync(int academyId, int? branchId, string name, int? excludeTeamId);
        Task<int> GetCurrentTeamsByAcademyId(int academyId);
        void CreateTeam(Team team);
        void UpdateTeam(Team team);
        void DeleteTeam(Team team);
    }
}
