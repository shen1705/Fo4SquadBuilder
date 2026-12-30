using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class TeamsController : Controller
{
    private readonly ITeamService _teamService;
    private readonly IPositionService _positionService;

    public TeamsController(ITeamService teamService, IPositionService positionService)
    {
        _teamService = teamService;
        _positionService = positionService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var summaries = await _teamService.GetTeamSummariesAsync(search);
        ViewBag.Search = search;
        return View(summaries);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var vm = await _teamService.GetSquadBuilderAsync(id.Value);
        if (vm is null) return NotFound();

        var availablePlayers = await _teamService.GetAvailablePlayersAsync(vm.Team);
        var positions = await _positionService.GetAllPositionsAsync();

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
            await _teamService.CreateTeamAsync(team);
            TempData["Success"] = $"Đã tạo đội hình \"{team.Name}\".";
            return RedirectToAction(nameof(Details), new { id = team.Id });
        }

        return View(team);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var team = await _teamService.GetTeamByIdAsync(id.Value);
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
                await _teamService.UpdateTeamAsync(team);
                TempData["Success"] = $"Đã cập nhật đội hình \"{team.Name}\".";
                return RedirectToAction(nameof(Details), new { id = team.Id });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _teamService.TeamExistsAsync(team.Id))
                    return NotFound();
                throw;
            }
        }

        return View(team);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var team = await _teamService.GetTeamForDeleteAsync(id.Value);
        if (team is null) return NotFound();

        return View(team);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deletedName = await _teamService.DeleteTeamAsync(id);
        if (deletedName is not null)
        {
            TempData["Success"] = $"Đã xóa đội hình \"{deletedName}\".";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPlayer(int teamId, int playerId, int assignedPositionId, int enhancementLevel = 5, bool isStarter = true)
    {
        var result = await _teamService.AddPlayerToTeamAsync(teamId, playerId, assignedPositionId, enhancementLevel, isStarter);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePlayerSlot(int teamId, int playerId, int assignedPositionId, int enhancementLevel, bool isStarter)
    {
        var result = await _teamService.UpdatePlayerSlotAsync(teamId, playerId, assignedPositionId, enhancementLevel, isStarter);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePlayer(int teamId, int playerId)
    {
        var result = await _teamService.RemovePlayerFromTeamAsync(teamId, playerId);
        if (result.Success)
        {
            TempData["Success"] = result.Message;
        }

        return RedirectToAction(nameof(Details), new { id = teamId });
    }
}
