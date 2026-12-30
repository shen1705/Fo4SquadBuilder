using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Services;

public interface IPlayerService
{
    Task<List<Player>> SearchPlayersAsync(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy);
    Task<Player?> GetPlayerDetailsAsync(int id);
    Task<Player?> GetPlayerForDeleteAsync(int id);
    Task<Player?> GetPlayerByIdAsync(int id);
    Task<bool> PlayerExistsAsync(int id);
    Task<int> GetPlayerCountAsync();
    Task CreatePlayerAsync(Player player);
    Task UpdatePlayerAsync(Player player);
    Task<string?> DeletePlayerAsync(int id);
}
