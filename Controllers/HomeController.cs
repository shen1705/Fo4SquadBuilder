using System.Diagnostics;
using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TeamCount = await _context.Teams.CountAsync();
        ViewBag.PlayerCount = await _context.Players.CountAsync();
        ViewBag.SeasonCount = await _context.Seasons.CountAsync();
        ViewBag.PositionCount = await _context.Positions.CountAsync();

        var recentTeams = await _context.Teams
            .Include(t => t.TeamPlayers)
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View(recentTeams);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
