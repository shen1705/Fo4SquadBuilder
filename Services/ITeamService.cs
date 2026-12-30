using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Models.ViewModels;

namespace Fo4SquadBuilder.Services;

public interface ITeamService
{
    Task<List<TeamSummaryViewModel>> GetTeamSummariesAsync(string? search);
    Task<List<Team>> GetRecentTeamsAsync(int count);
    Task<SquadBuilderViewModel?> GetSquadBuilderAsync(int id);
    Task<List<Player>> GetAvailablePlayersAsync(Team team);
    Task<Team?> GetTeamByIdAsync(int id);
    Task<Team?> GetTeamForDeleteAsync(int id);
    Task<bool> TeamExistsAsync(int id);
    Task<int> GetTeamCountAsync();
    Task CreateTeamAsync(Team team);
    Task UpdateTeamAsync(Team team);
    Task<string?> DeleteTeamAsync(int id);

    Task<ServiceResult> AddPlayerToTeamAsync(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter);
    Task<ServiceResult> UpdatePlayerSlotAsync(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter);
    Task<ServiceResult> RemovePlayerFromTeamAsync(int teamId, int playerId);
}
