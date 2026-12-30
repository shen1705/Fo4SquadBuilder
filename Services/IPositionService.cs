using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Services;

public interface IPositionService
{
    Task<List<Position>> GetAllPositionsAsync();
    Task<int> GetPositionCountAsync();
}
