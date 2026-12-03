using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

public class TrainRepository
{
    private readonly List<TrainRoute> _routes = new()
    {
        new TrainRoute { Id = 1, Number = "043К", Direction = "Київ — Івано-Франківськ" },
        new TrainRoute { Id = 2, Number = "715К", Direction = "Київ — Перемишль" },
        new TrainRoute { Id = 3, Number = "105К", Direction = "Київ — Одеса" }
    };

    public Task<List<TrainRoute>> GetRoutesAsync() => Task.FromResult(_routes.ToList());

    public Task AddRouteAsync(TrainRoute route)
    {
        route.Id = _routes.Count > 0 ? _routes.Max(r => r.Id) + 1 : 1;
        _routes.Add(route);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(TrainRoute route)
    {
        var existing = _routes.FirstOrDefault(r => r.Id == route.Id);
        if (existing != null)
            _routes.Remove(existing);
        return Task.CompletedTask;
    }
}
