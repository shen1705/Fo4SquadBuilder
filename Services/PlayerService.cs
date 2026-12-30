using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Repositories;

namespace Fo4SquadBuilder.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepo;

    public PlayerService(IPlayerRepository playerRepo)
    {
        _playerRepo = playerRepo;
    }

    public Task<List<Player>> SearchPlayersAsync(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy)
        => _playerRepo.GetFilteredAsync(search, seasonId, positionId, maxSalary, sortBy);

    public Task<Player?> GetPlayerDetailsAsync(int id) => _playerRepo.GetByIdWithDetailsAsync(id);

    public Task<Player?> GetPlayerForDeleteAsync(int id) => _playerRepo.GetByIdForDeleteAsync(id);

    public Task<Player?> GetPlayerByIdAsync(int id) => _playerRepo.FindByIdAsync(id);

    public Task<bool> PlayerExistsAsync(int id) => _playerRepo.ExistsAsync(id);

    public Task<int> GetPlayerCountAsync() => _playerRepo.CountAsync();

    public Task CreatePlayerAsync(Player player) => _playerRepo.AddAsync(player);

    public Task UpdatePlayerAsync(Player player) => _playerRepo.UpdateAsync(player);

    public async Task<string?> DeletePlayerAsync(int id)
    {
        var player = await _playerRepo.FindByIdAsync(id);
        if (player is null) return null;

        await _playerRepo.DeleteAsync(player);
        return player.Name;
    }
}
