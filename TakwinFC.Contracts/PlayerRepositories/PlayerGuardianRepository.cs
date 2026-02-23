using Microsoft.EntityFrameworkCore;
using Takwin.Data.DBEntities;
using Takwin.Infrastructure.Data;

namespace TakwinFC.Contracts.PlayerRepositories;

public class PlayerGuardianRepository : RepositoryBase<PlayerGuardian>, IPlayerGuardianRepository
{
    public PlayerGuardianRepository(TakwinFCDbContext context) : base(context)
    {
    }

    public void CreatePlayerGuardian(PlayerGuardian guardian) => Create(guardian);

    public void UpdatePlayerGuardian(PlayerGuardian guardian) => Update(guardian);

    public void DeletePlayerGuardian(PlayerGuardian guardian) => Delete(guardian);

    public async Task<IEnumerable<PlayerGuardian>> GetGuardiansByPlayerIdAsync(int playerId, CancellationToken cancellationToken = default)
    {
        return await FindByCondition(g => g.PlayerId == playerId)
            .ToListAsync(cancellationToken);
    }
}
