using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class PlayersController : Controller
{
    private readonly IPlayerService _playerService;
    private readonly ISeasonService _seasonService;
    private readonly IPositionService _positionService;

    public PlayersController(
        IPlayerService playerService,
        ISeasonService seasonService,
        IPositionService positionService)
    {
        _playerService = playerService;
        _seasonService = seasonService;
        _positionService = positionService;
    }

    public async Task<IActionResult> Index(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy)
    {
        var players = await _playerService.SearchPlayersAsync(search, seasonId, positionId, maxSalary, sortBy);

        ViewBag.Seasons = new SelectList(await _seasonService.GetAllSeasonsOrderedAsync(), "Id", "Code", seasonId);
        ViewBag.Positions = new SelectList(await _positionService.GetAllPositionsAsync(), "Id", "Code", positionId);
        ViewBag.Search = search;
        ViewBag.SeasonId = seasonId;
        ViewBag.PositionId = positionId;
        ViewBag.MaxSalary = maxSalary;
        ViewBag.SortBy = sortBy ?? "ovr_desc";

        return View(players);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var player = await _playerService.GetPlayerDetailsAsync(id.Value);
        if (player is null) return NotFound();

        return View(player);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Player
        {
            OVR = 112,
            Salary = 25,
            PAC = 110,
            SHO = 108,
            PAS = 105,
            DRI = 110,
            DEF = 70,
            PHY = 100
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,SeasonId,MainPositionId,OVR,Salary,PAC,SHO,PAS,DRI,DEF,PHY,Height,Weight,BodyType,ImageUrl")]
        Player player)
    {
        if (ModelState.IsValid)
        {
            await _playerService.CreatePlayerAsync(player);
            TempData["Success"] = $"Đã thêm {player.Name}.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(player.SeasonId, player.MainPositionId);
        return View(player);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var player = await _playerService.GetPlayerByIdAsync(id.Value);
        if (player is null) return NotFound();

        await PopulateDropdownsAsync(player.SeasonId, player.MainPositionId);
        return View(player);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,SeasonId,MainPositionId,OVR,Salary,PAC,SHO,PAS,DRI,DEF,PHY,Height,Weight,BodyType,ImageUrl")]
        Player player)
    {
        if (id != player.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _playerService.UpdatePlayerAsync(player);
                TempData["Success"] = $"Đã cập nhật {player.Name}.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _playerService.PlayerExistsAsync(player.Id))
                    return NotFound();
                throw;
            }
        }

        await PopulateDropdownsAsync(player.SeasonId, player.MainPositionId);
        return View(player);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var player = await _playerService.GetPlayerForDeleteAsync(id.Value);
        if (player is null) return NotFound();

        return View(player);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deletedName = await _playerService.DeletePlayerAsync(id);
        if (deletedName is not null)
        {
            TempData["Success"] = $"Đã xóa {deletedName}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? selectedSeasonId = null, int? selectedPositionId = null)
    {
        var seasons = await _seasonService.GetAllSeasonsOrderedAsync();
        var positions = await _positionService.GetAllPositionsAsync();

        ViewBag.SeasonId = new SelectList(seasons, "Id", "Code", selectedSeasonId);
        ViewBag.MainPositionId = new SelectList(positions, "Id", "Code", selectedPositionId);
    }
}
