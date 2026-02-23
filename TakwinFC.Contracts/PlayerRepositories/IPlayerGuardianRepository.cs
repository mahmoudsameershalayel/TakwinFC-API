using Takwin.Data.DBEntities;

namespace TakwinFC.Contracts.PlayerRepositories;

public interface IPlayerGuardianRepository
{
    void CreatePlayerGuardian(PlayerGuardian guardian);
    void UpdatePlayerGuardian(PlayerGuardian guardian);
    void DeletePlayerGuardian(PlayerGuardian guardian);
    Task<IEnumerable<PlayerGuardian>> GetGuardiansByPlayerIdAsync(int playerId, CancellationToken cancellationToken = default);
}
