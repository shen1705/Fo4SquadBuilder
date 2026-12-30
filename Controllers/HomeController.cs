using System.Diagnostics;
using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fo4SquadBuilder.Controllers;

public class HomeController : Controller
{
    private readonly ITeamService _teamService;
    private readonly IPlayerService _playerService;
    private readonly ISeasonService _seasonService;
    private readonly IPositionService _positionService;

    public HomeController(
        ITeamService teamService,
        IPlayerService playerService,
        ISeasonService seasonService,
        IPositionService positionService)
    {
        _teamService = teamService;
        _playerService = playerService;
        _seasonService = seasonService;
        _positionService = positionService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TeamCount = await _teamService.GetTeamCountAsync();
        ViewBag.PlayerCount = await _playerService.GetPlayerCountAsync();
        ViewBag.SeasonCount = await _seasonService.GetSeasonCountAsync();
        ViewBag.PositionCount = await _positionService.GetPositionCountAsync();

        var recentTeams = await _teamService.GetRecentTeamsAsync(5);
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
