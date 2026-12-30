using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Repositories;

public class SeasonRepository : ISeasonRepository
{
    private readonly AppDbContext _context;

    public SeasonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Season>> GetAllWithPlayersAsync()
    {
        return await _context.Seasons
            .Include(s => s.Players)
            .OrderBy(s => s.Code)
            .ToListAsync();
    }

    public async Task<List<Season>> GetAllOrderedByCodeAsync()
    {
        return await _context.Seasons
            .OrderBy(s => s.Code)
            .ToListAsync();
    }

    public async Task<Season?> GetByIdWithPlayersAsync(int id)
    {
        return await _context.Seasons
            .Include(s => s.Players)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Season?> FindByIdAsync(int id)
    {
        return await _context.Seasons.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Seasons.AnyAsync(s => s.Id == id);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        return excludeId.HasValue
            ? await _context.Seasons.AnyAsync(s => s.Code == code && s.Id != excludeId.Value)
            : await _context.Seasons.AnyAsync(s => s.Code == code);
    }

    public async Task<bool> HasPlayersAsync(int seasonId)
    {
        return await _context.Players.AnyAsync(p => p.SeasonId == seasonId);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Seasons.CountAsync();
    }

    public async Task AddAsync(Season season)
    {
        _context.Seasons.Add(season);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Season season)
    {
        _context.Update(season);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Season season)
    {
        _context.Seasons.Remove(season);
        await _context.SaveChangesAsync();
    }
}
