using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class SeasonsController : Controller
{
    private readonly ISeasonService _seasonService;

    public SeasonsController(ISeasonService seasonService)
    {
        _seasonService = seasonService;
    }

    public async Task<IActionResult> Index()
    {
        var seasons = await _seasonService.GetAllSeasonsWithPlayersAsync();
        return View(seasons);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,Name,IconUrl")] Season season)
    {
        season.Code = _seasonService.NormalizeCode(season.Code);
        if (await _seasonService.IsCodeDuplicateAsync(season.Code))
        {
            ModelState.AddModelError(nameof(Season.Code), "Mã mùa đã tồn tại.");
        }

        if (ModelState.IsValid)
        {
            await _seasonService.CreateSeasonAsync(season);
            TempData["Success"] = $"Đã thêm mùa thẻ {season.Code}.";
            return RedirectToAction(nameof(Index));
        }

        return View(season);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var season = await _seasonService.GetSeasonByIdAsync(id.Value);
        if (season is null) return NotFound();

        return View(season);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,IconUrl")] Season season)
    {
        if (id != season.Id) return NotFound();

        season.Code = _seasonService.NormalizeCode(season.Code);
        if (await _seasonService.IsCodeDuplicateAsync(season.Code, season.Id))
        {
            ModelState.AddModelError(nameof(Season.Code), "Mã mùa đã tồn tại.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _seasonService.UpdateSeasonAsync(season);
                TempData["Success"] = $"Đã cập nhật mùa thẻ {season.Code}.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _seasonService.SeasonExistsAsync(season.Id))
                    return NotFound();
                throw;
            }
        }

        return View(season);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var season = await _seasonService.GetSeasonForDeleteAsync(id.Value);
        if (season is null) return NotFound();

        return View(season);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _seasonService.DeleteSeasonAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
