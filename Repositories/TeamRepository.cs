using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly AppDbContext _context;

    public TeamRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Team>> GetAllWithPlayersAsync(string? search)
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

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<List<Team>> GetRecentWithPlayersAsync(int count)
    {
        return await _context.Teams
            .Include(t => t.TeamPlayers)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Team?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Teams
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
                    .ThenInclude(p => p!.Season)
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
                    .ThenInclude(p => p!.MainPosition)
            .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.AssignedPosition)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Team?> GetByIdWithTeamPlayersAsync(int id)
    {
        return await _context.Teams
            .Include(t => t.TeamPlayers)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Team?> FindByIdAsync(int id)
    {
        return await _context.Teams.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Teams.AnyAsync(t => t.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Teams.CountAsync();
    }

    public async Task AddAsync(Team team)
    {
        _context.Teams.Add(team);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Team team)
    {
        _context.Update(team);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Team team)
    {
        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
    }

    public async Task<TeamPlayer?> GetTeamPlayerAsync(int teamId, int playerId)
    {
        return await _context.TeamPlayers
            .FirstOrDefaultAsync(tp => tp.TeamId == teamId && tp.PlayerId == playerId);
    }

    public async Task<bool> TeamPlayerExistsAsync(int teamId, int playerId)
    {
        return await _context.TeamPlayers
            .AnyAsync(tp => tp.TeamId == teamId && tp.PlayerId == playerId);
    }

    public async Task<int> CountTeamPlayersAsync(int teamId, bool isStarter)
    {
        return await _context.TeamPlayers
            .CountAsync(tp => tp.TeamId == teamId && tp.IsStarter == isStarter);
    }

    public async Task AddTeamPlayerAsync(TeamPlayer teamPlayer)
    {
        _context.TeamPlayers.Add(teamPlayer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTeamPlayerAsync(TeamPlayer teamPlayer)
    {
        _context.TeamPlayers.Update(teamPlayer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTeamPlayerAsync(TeamPlayer teamPlayer)
    {
        _context.TeamPlayers.Remove(teamPlayer);
        await _context.SaveChangesAsync();
    }
}
