using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Repositories;

public interface ISeasonRepository
{
    Task<List<Season>> GetAllWithPlayersAsync();
    Task<List<Season>> GetAllOrderedByCodeAsync();
    Task<Season?> GetByIdWithPlayersAsync(int id);
    Task<Season?> FindByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<bool> HasPlayersAsync(int seasonId);
    Task<int> CountAsync();
    Task AddAsync(Season season);
    Task UpdateAsync(Season season);
    Task DeleteAsync(Season season);
}
