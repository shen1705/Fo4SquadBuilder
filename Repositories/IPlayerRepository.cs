using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Repositories;

public interface IPlayerRepository
{
    Task<List<Player>> GetFilteredAsync(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy);
    Task<List<Player>> GetAvailableForTeamAsync(HashSet<int> excludedPlayerIds);
    Task<Player?> GetByIdWithDetailsAsync(int id);
    Task<Player?> GetByIdForDeleteAsync(int id);
    Task<Player?> FindByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> CountAsync();
    Task AddAsync(Player player);
    Task UpdateAsync(Player player);
    Task DeleteAsync(Player player);
}
