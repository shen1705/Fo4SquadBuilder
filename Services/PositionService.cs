using Fo4SquadBuilder.Models;
using Fo4SquadBuilder.Repositories;

namespace Fo4SquadBuilder.Services;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepo;

    public PositionService(IPositionRepository positionRepo)
    {
        _positionRepo = positionRepo;
    }

    public Task<List<Position>> GetAllPositionsAsync() => _positionRepo.GetAllOrderedAsync();

    public Task<int> GetPositionCountAsync() => _positionRepo.CountAsync();
}
