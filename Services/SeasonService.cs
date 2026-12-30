using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Repositories;

namespace Fo4SquadBuilder.Services;

public class SeasonService : ISeasonService
{
    private readonly ISeasonRepository _seasonRepo;

    public SeasonService(ISeasonRepository seasonRepo)
    {
        _seasonRepo = seasonRepo;
    }

    public Task<List<Season>> GetAllSeasonsWithPlayersAsync() => _seasonRepo.GetAllWithPlayersAsync();

    public Task<List<Season>> GetAllSeasonsOrderedAsync() => _seasonRepo.GetAllOrderedByCodeAsync();

    public Task<Season?> GetSeasonByIdAsync(int id) => _seasonRepo.FindByIdAsync(id);

    public Task<Season?> GetSeasonForDeleteAsync(int id) => _seasonRepo.GetByIdWithPlayersAsync(id);

    public Task<bool> SeasonExistsAsync(int id) => _seasonRepo.ExistsAsync(id);

    public Task<bool> IsCodeDuplicateAsync(string code, int? excludeId = null)
        => _seasonRepo.CodeExistsAsync(NormalizeCode(code), excludeId);

    public Task<int> GetSeasonCountAsync() => _seasonRepo.CountAsync();

    public string NormalizeCode(string code) => code.Trim().ToUpperInvariant();

    public Task CreateSeasonAsync(Season season)
    {
        season.Code = NormalizeCode(season.Code);
        return _seasonRepo.AddAsync(season);
    }

    public Task UpdateSeasonAsync(Season season)
    {
        season.Code = NormalizeCode(season.Code);
        return _seasonRepo.UpdateAsync(season);
    }

    public async Task<ServiceResult> DeleteSeasonAsync(int id)
    {
        var season = await _seasonRepo.FindByIdAsync(id);
        if (season is null)
        {
            return new ServiceResult(false, "Không tìm thấy mùa thẻ.");
        }

        if (await _seasonRepo.HasPlayersAsync(id))
        {
            return new ServiceResult(false, $"Không thể xóa mùa {season.Code} vì đang có cầu thủ sử dụng.");
        }

        await _seasonRepo.DeleteAsync(season);
        return new ServiceResult(true, $"Đã xóa mùa thẻ {season.Code}.");
    }
}
