using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class PlayersController : Controller
{
    private readonly AppDbContext _context;

    public PlayersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy)
    {
        var query = _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Include(p => p.TeamPlayers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(p => p.Name.Contains(keyword));
        }

        if (seasonId.HasValue)
        {
            query = query.Where(p => p.SeasonId == seasonId.Value);
        }

        if (positionId.HasValue)
        {
            query = query.Where(p => p.MainPositionId == positionId.Value);
        }

        if (maxSalary.HasValue)
        {
            query = query.Where(p => p.Salary <= maxSalary.Value);
        }

        query = sortBy switch
        {
            "salary_asc" => query.OrderBy(p => p.Salary).ThenByDescending(p => p.OVR),
            "pac_desc" => query.OrderByDescending(p => p.PAC).ThenByDescending(p => p.OVR),
            "name_asc" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.OVR).ThenBy(p => p.Salary)
        };

        ViewBag.Seasons = new SelectList(await _context.Seasons.OrderBy(s => s.Code).ToListAsync(), "Id", "Code", seasonId);
        ViewBag.Positions = new SelectList(await _context.Positions.OrderBy(p => p.Id).ToListAsync(), "Id", "Code", positionId);
        ViewBag.Search = search;
        ViewBag.SeasonId = seasonId;
        ViewBag.PositionId = positionId;
        ViewBag.MaxSalary = maxSalary;
        ViewBag.SortBy = sortBy ?? "ovr_desc";

        var players = await query.ToListAsync();
        return View(players);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var player = await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Include(p => p.TeamPlayers)
                .ThenInclude(tp => tp.Team)
            .Include(p => p.TeamPlayers)
                .ThenInclude(tp => tp.AssignedPosition)
            .FirstOrDefaultAsync(p => p.Id == id);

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
        [Bind("Name,SeasonId,MainPositionId,OVR,Salary,PAC,SHO,PAS,DRI,DEF,PHY,Height,Weight,BodyType")]
        Player player)
    {
        if (ModelState.IsValid)
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm cầu thủ {player.Name} thành công.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(player.SeasonId, player.MainPositionId);
        return View(player);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var player = await _context.Players.FindAsync(id);
        if (player is null) return NotFound();

        await PopulateDropdownsAsync(player.SeasonId, player.MainPositionId);
        return View(player);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,SeasonId,MainPositionId,OVR,Salary,PAC,SHO,PAS,DRI,DEF,PHY,Height,Weight,BodyType")]
        Player player)
    {
        if (id != player.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(player);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật cầu thủ {player.Name}.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Players.AnyAsync(p => p.Id == player.Id))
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

        var player = await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Include(p => p.TeamPlayers)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (player is null) return NotFound();

        return View(player);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player is not null)
        {
            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa cầu thủ {player.Name}.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? selectedSeasonId = null, int? selectedPositionId = null)
    {
        var seasons = await _context.Seasons.OrderBy(s => s.Code).ToListAsync();
        var positions = await _context.Positions.OrderBy(p => p.Id).ToListAsync();

        ViewBag.SeasonId = new SelectList(seasons, "Id", "Code", selectedSeasonId);
        ViewBag.MainPositionId = new SelectList(positions, "Id", "Code", selectedPositionId);
    }
}
