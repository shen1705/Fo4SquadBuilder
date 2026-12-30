using Fo4SquadBuilder.Data;
using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Position>> GetAllOrderedAsync()
    {
        return await _context.Positions.OrderBy(p => p.Id).ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Positions.AnyAsync(p => p.Id == id);
    }

    public async Task<int> CountAsync()
    {
        return await _context.Positions.CountAsync();
    }
}
