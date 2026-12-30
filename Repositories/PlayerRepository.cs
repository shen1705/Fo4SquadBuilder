using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly AppDbContext _context;

    public PlayerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Player>> GetFilteredAsync(string? search, int? seasonId, int? positionId, int? maxSalary, string? sortBy)
    {
        var query = _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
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

        return await query.ToListAsync();
    }

    public async Task<List<Player>> GetAvailableForTeamAsync(HashSet<int> excludedPlayerIds)
    {
        return await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Where(p => !excludedPlayerIds.Contains(p.Id))
            .OrderByDescending(p => p.OVR)
            .ToListAsync();
    }

    public async Task<Player?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Include(p => p.TeamPlayers)
                .ThenInclude(tp => tp.Team)
            .Include(p => p.TeamPlayers)
                .ThenInclude(tp => tp.AssignedPosition)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Player?> GetByIdForDeleteAsync(int id)
    {
        return await _context.Players
            .Include(p => p.Season)
            .Include(p => p.MainPosition)
            .Include(p => p.TeamPlayers)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Player?> FindByIdAsync(int id)
    {
        return await _context.Players.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Players.AnyAsync(p => p.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Players.CountAsync();
    }

    public async Task AddAsync(Player player)
    {
        _context.Players.Add(player);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Player player)
    {
        _context.Update(player);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Player player)
    {
        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
    }
}
