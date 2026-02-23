using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Takwin.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.PlayerRepositories
{
    public interface IPlayerRepository : IRepositoryBase<Player>
    {
        Task<PagedList<Player>> GetAllPlayersAsync(int academyId , PlayerParameters parameters);
        Task<Player?> GetPlayerByIdAsync(int id);
        Task<Player?> GetPlayerByIdWithDetailsAsync(int id);
        Task<List<Player>> GetPlayersByTeamIdAsync(int teamId);
        Task<List<Player>> GetPlayersByBranchIdAsync(int branchId);
        Task<bool> PlayerExistsAsync(int id);
        Task<bool> IsNationalIdUniqueAsync(string nationalId, int academyId, int? excludePlayerId);
        Task<int> GetCurrentPlayersByAcademyIdAsync(int academyId);
        void CreatePlayer(Player player);
        void UpdatePlayer(Player player);
        void DeletePlayer(Player player);
    }
}
