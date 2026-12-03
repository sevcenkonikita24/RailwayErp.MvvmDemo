using RailwayErp.Core.Models;

namespace RailwayErp.Core.Repositories;

public interface ITrainRouteRepository
{
    Task InitAsync();
    Task<List<TrainRoute>> GetAllAsync();
    Task<TrainRoute?> GetByIdAsync(int id);
    Task SaveAsync(TrainRoute route);
    Task DeleteAsync(TrainRoute route);
    Task<List<SyncQueueItem>> GetPendingSyncItemsAsync();
    Task CloseAsync();
}
