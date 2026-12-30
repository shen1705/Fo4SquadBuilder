using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class TeamsController : Controller
{
    private readonly AppDbContext _context;

    public TeamsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Teams
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(t => t.Name.Contains(keyword) || t.Formation.Contains(keyword));
        }

        var teams = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        var summaries = teams.Select(t =>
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

        ViewBag.Search = search;
        return View(summaries);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var team = await _context.Teams
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
                    .ThenInclude(p => p!.Season)
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
                    .ThenInclude(p => p!.MainPosition)
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.AssignedPosition)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (team is null) return NotFound();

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

        var vm = new SquadBuilderViewModel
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

        var existingPlayerIds = team.TeamPlayers.Select(tp => tp.PlayerId).ToHashSet();
        var availablePlayers = await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Where(p => !existingPlayerIds.Contains(p.Id))
            .OrderByDescending(p => p.OVR)
            .ToListAsync();

        var positions = await _context.Positions.OrderBy(p => p.Id).ToListAsync();

        ViewBag.AvailablePlayers = availablePlayers.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = $"[{p.Season?.Code}] {p.Name} ({p.MainPosition?.Code} - OVR {p.OVR} - Lương {p.Salary})"
        }).ToList();

        ViewBag.Positions = new SelectList(positions, "Id", "Code");
        ViewBag.AllPositions = positions;

        return View(vm);
    }

    public IActionResult Create()
    {
        return View(new Team { Formation = "4-3-3", MaxSalary = 315 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Formation,MaxSalary")] Team team)
    {
        if (ModelState.IsValid)
        {
            team.CreatedAt = DateTime.Now;
            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo đội hình \"{team.Name}\". Hãy thêm cầu thủ vào đội!";
            return RedirectToAction(nameof(Details), new { id = team.Id });
        }

        return View(team);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var team = await _context.Teams.FindAsync(id);
        if (team is null) return NotFound();

        return View(team);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Formation,MaxSalary,CreatedAt")] Team team)
    {
        if (id != team.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(team);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật đội hình \"{team.Name}\".";
                return RedirectToAction(nameof(Details), new { id = team.Id });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Teams.AnyAsync(t => t.Id == team.Id))
                    return NotFound();
                throw;
            }
        }

        return View(team);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var team = await _context.Teams
            .Include(t => t.TeamPlayers)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (team is null) return NotFound();

        return View(team);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is not null)
        {
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa đội hình \"{team.Name}\".";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPlayer(int teamId, int playerId, int assignedPositionId, int enhancementLevel = 5, bool isStarter = true)
    {
        var teamExists = await _context.Teams.AnyAsync(t => t.Id == teamId);
        var playerExists = await _context.Players.AnyAsync(p => p.Id == playerId);
        var posExists = await _context.Positions.AnyAsync(p => p.Id == assignedPositionId);

        if (!teamExists || !playerExists || !posExists)
        {
            TempData["Error"] = "Thông tin đội hình, cầu thủ hoặc vị trí không hợp lệ.";
            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        var duplicate = await _context.TeamPlayers
            .AnyAsync(tp => tp.TeamId == teamId && tp.PlayerId == playerId);
        if (duplicate)
        {
            TempData["Error"] = "Cầu thủ này đã có trong đội hình!";
            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        var currentCount = await _context.TeamPlayers
            .CountAsync(tp => tp.TeamId == teamId && tp.IsStarter == isStarter);

        if (isStarter && currentCount >= 11)
        {
            TempData["Error"] = "Đội hình đá chính đã đủ 11 cầu thủ. Hãy bỏ chọn Đá chính để thêm vào Dự bị.";
            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        if (!isStarter && currentCount >= 7)
        {
            TempData["Error"] = "Danh sách dự bị đã đủ tối đa 7 cầu thủ.";
            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        var link = new TeamPlayer
        {
            TeamId = teamId,
            PlayerId = playerId,
            AssignedPositionId = assignedPositionId,
            EnhancementLevel = Math.Clamp(enhancementLevel, 1, 8),
            IsStarter = isStarter
        };

        _context.TeamPlayers.Add(link);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đã thêm cầu thủ vào đội hình.";
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePlayerSlot(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter)
    {
        var link = await _context.TeamPlayers
            .FirstOrDefaultAsync(tp => tp.TeamId == teamId && tp.PlayerId == playerId);

        if (link is null)
        {
            TempData["Error"] = "Không tìm thấy cầu thủ trong đội hình.";
            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        if (link.IsStarter != isStarter)
        {
            var targetCount = await _context.TeamPlayers
                .CountAsync(tp => tp.TeamId == teamId && tp.IsStarter == isStarter);

            if (isStarter && targetCount >= 11)
            {
                TempData["Error"] = "Đội hình đá chính đã đủ 11 cầu thủ, không thể chuyển thêm từ dự bị.";
                return RedirectToAction(nameof(Details), new { id = teamId });
            }

            if (!isStarter && targetCount >= 7)
            {
                TempData["Error"] = "Danh sách dự bị đã đủ 7 cầu thủ.";
                return RedirectToAction(nameof(Details), new { id = teamId });
            }
        }

        link.AssignedPositionId = assignedPositionId;
        link.EnhancementLevel = Math.Clamp(enhancementLevel, 1, 8);
        link.IsStarter = isStarter;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật vị trí và mức thẻ cầu thủ.";
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePlayer(int teamId, int playerId)
    {
        var link = await _context.TeamPlayers
            .FirstOrDefaultAsync(tp => tp.TeamId == teamId && tp.PlayerId == playerId);

        if (link is not null)
        {
            _context.TeamPlayers.Remove(link);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã gỡ cầu thủ khỏi đội hình.";
        }

        return RedirectToAction(nameof(Details), new { id = teamId });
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
