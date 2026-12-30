using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Models.ViewModels;
using Fo4SquadBuilder.Repositories;

namespace Fo4SquadBuilder.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepo;
    private readonly IPlayerRepository _playerRepo;
    private readonly IPositionRepository _positionRepo;

    public TeamService(
        ITeamRepository teamRepo,
        IPlayerRepository playerRepo,
        IPositionRepository positionRepo)
    {
        _teamRepo = teamRepo;
        _playerRepo = playerRepo;
        _positionRepo = positionRepo;
    }

    public async Task<List<TeamSummaryViewModel>> GetTeamSummariesAsync(string? search)
    {
        var teams = await _teamRepo.GetAllWithPlayersAsync(search);
        return teams.Select(t =>
        {
            var starters = t.TeamPlayers.Where(tp => tp.IsStarter && tp.Player is not null).ToList();
            var subs = t.TeamPlayers.Where(tp => !tp.IsStarter).ToList();

            return new TeamSummaryViewModel
            {
                Team = t,
                StarterCount = starters.Count,
                SubCount = subs.Count,
                TotalSalary = starters.Sum(tp => tp.Player!.Salary),
                AvgOVR = starters.Count > 0
                    ? Math.Round(starters.Average(tp => tp.Player!.OVR + SquadBuilderViewModel.GetEnhancementBonus(tp.EnhancementLevel)), 1)
                    : 0
            };
        }).ToList();
    }

    public Task<List<Team>> GetRecentTeamsAsync(int count)
    {
        return _teamRepo.GetRecentWithPlayersAsync(count);
    }

    public async Task<SquadBuilderViewModel?> GetSquadBuilderAsync(int id)
    {
        var team = await _teamRepo.GetByIdWithDetailsAsync(id);
        if (team is null) return null;

        var slots = team.TeamPlayers
            .Where(tp => tp.Player is not null && tp.AssignedPosition is not null)
            .Select(tp => new SquadSlotItem
            {
                Link = tp,
                Player = tp.Player!,
                AssignedPosition = tp.AssignedPosition!,
                Bonus = SquadBuilderViewModel.GetEnhancementBonus(tp.EnhancementLevel)
            })
            .ToList();

        var starters = slots
            .Where(s => s.Link.IsStarter)
            .OrderBy(s => LineOrder(s.AssignedPosition.LineGroup))
            .ThenBy(s => s.AssignedPosition.Id)
            .ToList();

        var subs = slots
            .Where(s => !s.Link.IsStarter)
            .OrderByDescending(s => s.EffectiveOVR)
            .ToList();

        return new SquadBuilderViewModel
        {
            Team = team,
            Starters = starters,
            Substitutes = subs,
            TotalSalary = starters.Sum(s => s.Player.Salary),
            AvgOVR = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectiveOVR), 1) : 0,
            AvgPAC = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectivePAC), 1) : 0,
            AvgSHO = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectiveSHO), 1) : 0,
            AvgPAS = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectivePAS), 1) : 0,
            AvgDRI = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectiveDRI), 1) : 0,
            AvgDEF = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectiveDEF), 1) : 0,
            AvgPHY = starters.Count > 0 ? Math.Round(starters.Average(s => s.EffectivePHY), 1) : 0
        };
    }

    public Task<List<Player>> GetAvailablePlayersAsync(Team team)
    {
        var existingPlayerIds = team.TeamPlayers.Select(tp => tp.PlayerId).ToHashSet();
        return _playerRepo.GetAvailableForTeamAsync(existingPlayerIds);
    }

    public Task<Team?> GetTeamByIdAsync(int id) => _teamRepo.FindByIdAsync(id);

    public Task<Team?> GetTeamForDeleteAsync(int id) => _teamRepo.GetByIdWithTeamPlayersAsync(id);

    public Task<bool> TeamExistsAsync(int id) => _teamRepo.ExistsAsync(id);

    public Task<int> GetTeamCountAsync() => _teamRepo.CountAsync();

    public Task CreateTeamAsync(Team team)
    {
        team.CreatedAt = DateTime.Now;
        return _teamRepo.AddAsync(team);
    }

    public Task UpdateTeamAsync(Team team) => _teamRepo.UpdateAsync(team);

    public async Task<string?> DeleteTeamAsync(int id)
    {
        var team = await _teamRepo.FindByIdAsync(id);
        if (team is null) return null;

        await _teamRepo.DeleteAsync(team);
        return team.Name;
    }

    public async Task<ServiceResult> AddPlayerToTeamAsync(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter)
    {
        var teamExists = await _teamRepo.ExistsAsync(teamId);
        var playerExists = await _playerRepo.ExistsAsync(playerId);
        var posExists = await _positionRepo.ExistsAsync(assignedPositionId);

        if (!teamExists || !playerExists || !posExists)
        {
            return new ServiceResult(false, "Thông tin đội hình, cầu thủ hoặc vị trí không hợp lệ.");
        }

        if (await _teamRepo.TeamPlayerExistsAsync(teamId, playerId))
        {
            return new ServiceResult(false, "Cầu thủ này đã có trong đội hình.");
        }

        var currentCount = await _teamRepo.CountTeamPlayersAsync(teamId, isStarter);
        if (isStarter && currentCount >= 11)
        {
            return new ServiceResult(false, "Đội hình chính đã đủ 11 cầu thủ. Bỏ chọn Đá chính để thêm vào dự bị.");
        }

        if (!isStarter && currentCount >= 7)
        {
            return new ServiceResult(false, "Danh sách dự bị đã đủ 7 cầu thủ.");
        }

        var link = new TeamPlayer
        {
            TeamId = teamId,
            PlayerId = playerId,
            AssignedPositionId = assignedPositionId,
            EnhancementLevel = Math.Clamp(enhancementLevel, 1, 8),
            IsStarter = isStarter
        };

        await _teamRepo.AddTeamPlayerAsync(link);
        return new ServiceResult(true, "Đã thêm cầu thủ vào đội hình.");
    }

    public async Task<ServiceResult> UpdatePlayerSlotAsync(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter)
    {
        var link = await _teamRepo.GetTeamPlayerAsync(teamId, playerId);
        if (link is null)
        {
            return new ServiceResult(false, "Không tìm thấy cầu thủ trong đội hình.");
        }

        if (!await _positionRepo.ExistsAsync(assignedPositionId))
        {
            return new ServiceResult(false, "Vị trí không hợp lệ.");
        }

        if (link.IsStarter != isStarter)
        {
            var targetCount = await _teamRepo.CountTeamPlayersAsync(teamId, isStarter);
            if (isStarter && targetCount >= 11)
            {
                return new ServiceResult(false, "Đội hình chính đã đủ 11 cầu thủ.");
            }

            if (!isStarter && targetCount >= 7)
            {
                return new ServiceResult(false, "Danh sách dự bị đã đủ 7 cầu thủ.");
            }
        }

        link.AssignedPositionId = assignedPositionId;
        link.EnhancementLevel = Math.Clamp(enhancementLevel, 1, 8);
        link.IsStarter = isStarter;

        await _teamRepo.UpdateTeamPlayerAsync(link);
        return new ServiceResult(true, "Đã cập nhật vị trí và mức thẻ.");
    }

    public async Task<ServiceResult> RemovePlayerFromTeamAsync(int teamId, int playerId)
    {
        var link = await _teamRepo.GetTeamPlayerAsync(teamId, playerId);
        if (link is null)
        {
            return new ServiceResult(false, "Không tìm thấy cầu thủ trong đội hình.");
        }

        await _teamRepo.DeleteTeamPlayerAsync(link);
        return new ServiceResult(true, "Đã gỡ cầu thủ khỏi đội hình.");
    }

    private static int LineOrder(string lineGroup) => lineGroup switch
    {
        "FW" => 1,
        "MF" => 2,
        "DF" => 3,
        "GK" => 4,
        _ => 5
    };
}
