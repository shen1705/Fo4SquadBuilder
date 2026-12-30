using System.Text.Json;
using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Data;

public static class DbInitializer
{
    private record SeedRoot(
        List<SeasonDto> Seasons,
        List<PositionDto> Positions,
        List<PlayerDto> Players,
        List<TeamDto> Teams);

    private record SeasonDto(string Code, string Name, string? IconUrl);
    private record PositionDto(string Code, string Name, string LineGroup);
    private record PlayerDto(
        string Name,
        string SeasonCode,
        string MainPositionCode,
        int OVR,
        int Salary,
        int PAC,
        int SHO,
        int PAS,
        int DRI,
        int DEF,
        int PHY,
        int Height,
        int Weight,
        string BodyType,
        string? ImageUrl);

    private record TeamDto(
        string Name,
        string Formation,
        int MaxSalary,
        List<TeamPlayerDto> Players);

    private record TeamPlayerDto(
        string PlayerName,
        string AssignedPositionCode,
        int EnhancementLevel,
        bool IsStarter);

    public static async Task SeedAsync(AppDbContext db, string jsonPath)
    {
        await db.Database.MigrateAsync();
        if (!File.Exists(jsonPath)) return;

        var json = await File.ReadAllTextAsync(jsonPath);
        var data = JsonSerializer.Deserialize<SeedRoot>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (data is null) return;

        if (await db.Seasons.AnyAsync())
        {
            await BackfillMediaUrlsAsync(db, data);
            return;
        }

        var seasons = data.Seasons
            .Select(s => new Season { Code = s.Code, Name = s.Name, IconUrl = s.IconUrl })
            .ToList();
        var positions = data.Positions
            .Select(p => new Position { Code = p.Code, Name = p.Name, LineGroup = p.LineGroup })
            .ToList();

        db.Seasons.AddRange(seasons);
        db.Positions.AddRange(positions);
        await db.SaveChangesAsync();

        var seasonMap = seasons.ToDictionary(s => s.Code, s => s.Id);
        var posMap = positions.ToDictionary(p => p.Code, p => p.Id);

        var players = data.Players
            .Where(p => seasonMap.ContainsKey(p.SeasonCode) && posMap.ContainsKey(p.MainPositionCode))
            .Select(p => new Player
            {
                Name = p.Name,
                SeasonId = seasonMap[p.SeasonCode],
                MainPositionId = posMap[p.MainPositionCode],
                OVR = p.OVR,
                Salary = p.Salary,
                PAC = p.PAC,
                SHO = p.SHO,
                PAS = p.PAS,
                DRI = p.DRI,
                DEF = p.DEF,
                PHY = p.PHY,
                Height = p.Height,
                Weight = p.Weight,
                BodyType = p.BodyType,
                ImageUrl = p.ImageUrl
            })
            .ToList();

        db.Players.AddRange(players);
        await db.SaveChangesAsync();

        var playerMap = players
            .GroupBy(p => p.Name)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (var tDto in data.Teams)
        {
            var team = new Team
            {
                Name = tDto.Name,
                Formation = tDto.Formation,
                MaxSalary = tDto.MaxSalary
            };
            db.Teams.Add(team);
            await db.SaveChangesAsync();

            var links = tDto.Players
                .Where(tp => playerMap.ContainsKey(tp.PlayerName) && posMap.ContainsKey(tp.AssignedPositionCode))
                .GroupBy(tp => playerMap[tp.PlayerName])
                .Select(g =>
                {
                    var tp = g.First();
                    return new TeamPlayer
                    {
                        TeamId = team.Id,
                        PlayerId = g.Key,
                        AssignedPositionId = posMap[tp.AssignedPositionCode],
                        EnhancementLevel = Math.Clamp(tp.EnhancementLevel, 1, 8),
                        IsStarter = tp.IsStarter
                    };
                });

            db.TeamPlayers.AddRange(links);
            await db.SaveChangesAsync();
        }
    }

    private static async Task BackfillMediaUrlsAsync(AppDbContext db, SeedRoot data)
    {
        var seasonIcons = data.Seasons
            .Where(s => !string.IsNullOrWhiteSpace(s.IconUrl))
            .ToDictionary(s => s.Code, s => s.IconUrl!, StringComparer.OrdinalIgnoreCase);

        var playerImages = data.Players
            .Where(p => !string.IsNullOrWhiteSpace(p.ImageUrl))
            .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().ImageUrl!, StringComparer.OrdinalIgnoreCase);

        var changed = false;

        var seasonsMissingIcon = await db.Seasons.Where(s => string.IsNullOrEmpty(s.IconUrl)).ToListAsync();
        foreach (var s in seasonsMissingIcon)
        {
            if (seasonIcons.TryGetValue(s.Code, out var iconUrl))
            {
                s.IconUrl = iconUrl;
                changed = true;
            }
        }

        var playersMissingImg = await db.Players.Where(p => string.IsNullOrEmpty(p.ImageUrl)).ToListAsync();
        foreach (var p in playersMissingImg)
        {
            if (playerImages.TryGetValue(p.Name, out var imgUrl))
            {
                p.ImageUrl = imgUrl;
                changed = true;
            }
        }

        if (changed)
        {
            await db.SaveChangesAsync();
        }
    }
}
