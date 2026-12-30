using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Services;

public interface ISeasonService
{
    Task<List<Season>> GetAllSeasonsWithPlayersAsync();
    Task<List<Season>> GetAllSeasonsOrderedAsync();
    Task<Season?> GetSeasonByIdAsync(int id);
    Task<Season?> GetSeasonForDeleteAsync(int id);
    Task<bool> SeasonExistsAsync(int id);
    Task<bool> IsCodeDuplicateAsync(string code, int? excludeId = null);
    Task<int> GetSeasonCountAsync();
    string NormalizeCode(string code);
    Task CreateSeasonAsync(Season season);
    Task UpdateSeasonAsync(Season season);
    Task<ServiceResult> DeleteSeasonAsync(int id);
}
