using Microsoft.AppCenter.Analytics;
using Microsoft.Extensions.Logging;
using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

public class TrainRepository
{
    private readonly ILogger<TrainRepository> _logger;
    private readonly List<TrainRoute> _routes = new()
    {
        new TrainRoute { Id = 1, Number = "043К", Direction = "Київ — Івано-Франківськ" },
        new TrainRoute { Id = 2, Number = "715К", Direction = "Київ — Перемишль" }
    };

    public TrainRepository(ILogger<TrainRepository> logger)
    {
        _logger = logger;
    }

    public async Task<List<TrainRoute>> GetRoutesAsync()
    {
        _logger.LogInformation("Завантаження маршрутів із репозиторію розпочато");
        try
        {
            await Task.Delay(150);
            _logger.LogInformation("Успішно завантажено {Count} маршрутів", _routes.Count);
            Analytics.TrackEvent("RoutesLoaded", new Dictionary<string, string> { { "Count", _routes.Count.ToString() } });
            return _routes.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка завантаження маршрутів із репозиторію");
            throw;
        }
    }

    public async Task<bool> AddRouteAsync(TrainRoute route)
    {
        if (string.IsNullOrWhiteSpace(route.Number) || string.IsNullOrWhiteSpace(route.Direction))
        {
            _logger.LogWarning("Спроба зберегти маршрут із порожнім номером або напрямком");
            return false;
        }

        try
        {
            await Task.Delay(100);
            route.Id = _routes.Count + 1;
            _routes.Add(route);
            _logger.LogInformation("Маршрут {Number} ({Direction}) успішно збережено", route.Number, route.Direction);
            Analytics.TrackEvent("RouteSaved", new Dictionary<string, string> { { "Number", route.Number } });
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Критична помилка збереження маршруту {Number}", route.Number);
            return false;
        }
    }
}
