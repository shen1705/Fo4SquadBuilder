using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class SeasonsController : Controller
{
    private readonly AppDbContext _context;

    public SeasonsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var seasons = await _context.Seasons
            .Include(s => s.Players)
            .OrderBy(s => s.Code)
            .ToListAsync();
        return View(seasons);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,Name")] Season season)
    {
        season.Code = season.Code.Trim().ToUpperInvariant();
        if (await _context.Seasons.AnyAsync(s => s.Code == season.Code))
        {
            ModelState.AddModelError(nameof(Season.Code), "Mã mùa thẻ này đã tồn tại.");
        }

        if (ModelState.IsValid)
        {
            _context.Seasons.Add(season);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm mùa thẻ {season.Code}.";
            return RedirectToAction(nameof(Index));
        }

        return View(season);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var season = await _context.Seasons.FindAsync(id);
        if (season is null) return NotFound();

        return View(season);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name")] Season season)
    {
        if (id != season.Id) return NotFound();

        season.Code = season.Code.Trim().ToUpperInvariant();
        if (await _context.Seasons.AnyAsync(s => s.Code == season.Code && s.Id != season.Id))
        {
            ModelState.AddModelError(nameof(Season.Code), "Mã mùa thẻ này đã tồn tại.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(season);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật mùa thẻ {season.Code}.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Seasons.AnyAsync(s => s.Id == season.Id))
                    return NotFound();
                throw;
            }
        }

        return View(season);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var season = await _context.Seasons
            .Include(s => s.Players)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (season is null) return NotFound();

        return View(season);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var season = await _context.Seasons.FindAsync(id);
        if (season is null) return RedirectToAction(nameof(Index));

        if (await _context.Players.AnyAsync(p => p.SeasonId == id))
        {
            TempData["Error"] = $"Không thể xóa mùa thẻ {season.Code} vì đang có cầu thủ sử dụng.";
            return RedirectToAction(nameof(Index));
        }

        _context.Seasons.Remove(season);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa mùa thẻ {season.Code}.";
        return RedirectToAction(nameof(Index));
    }
}
