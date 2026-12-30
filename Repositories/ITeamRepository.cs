using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Repositories;

public interface ITeamRepository
{
    Task<List<Team>> GetAllWithPlayersAsync(string? search);
    Task<List<Team>> GetRecentWithPlayersAsync(int count);
    Task<Team?> GetByIdWithDetailsAsync(int id);
    Task<Team?> GetByIdWithTeamPlayersAsync(int id);
    Task<Team?> FindByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> CountAsync();
    Task AddAsync(Team team);
    Task UpdateAsync(Team team);
    Task DeleteAsync(Team team);

    Task<TeamPlayer?> GetTeamPlayerAsync(int teamId, int playerId);
    Task<bool> TeamPlayerExistsAsync(int teamId, int playerId);
    Task<int> CountTeamPlayersAsync(int teamId, bool isStarter);
    Task AddTeamPlayerAsync(TeamPlayer teamPlayer);
    Task UpdateTeamPlayerAsync(TeamPlayer teamPlayer);
    Task DeleteTeamPlayerAsync(TeamPlayer teamPlayer);
}
