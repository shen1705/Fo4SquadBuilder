using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Repositories;

public interface IPositionRepository
{
    Task<List<Position>> GetAllOrderedAsync();
    Task<bool> ExistsAsync(int id);
    Task<int> CountAsync();
}
