using SQLite;
using RailwayErp.Core.Models;

namespace RailwayErp.Core.Repositories;

// 4. Репозиторій на SQLite із веденням черги офлайн-змін SyncQueue
public class TrainRouteRepository : ITrainRouteRepository
{
    private readonly SQLiteAsyncConnection _db;
    private bool _initialized;

    public TrainRouteRepository(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        if (_initialized) return;
        await _db.CreateTableAsync<TrainRoute>();
        await _db.CreateTableAsync<SyncQueueItem>();
        _initialized = true;
    }

    public async Task<List<TrainRoute>> GetAllAsync()
    {
        await InitAsync();
        return await _db.Table<TrainRoute>().ToListAsync();
    }

    public async Task<TrainRoute?> GetByIdAsync(int id)
    {
        await InitAsync();
        return await _db.Table<TrainRoute>().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task SaveAsync(TrainRoute route)
    {
        await InitAsync();
        string operation;
        if (route.Id == 0)
        {
            await _db.InsertAsync(route);
            operation = "CREATE";
        }
        else
        {
            await _db.UpdateAsync(route);
            operation = "UPDATE";
        }

        await _db.InsertAsync(new SyncQueueItem
        {
            EntityType = nameof(TrainRoute),
            EntityId = route.Id,
            Operation = operation,
            CreatedAtUtc = DateTime.UtcNow
        });
    }

    public async Task DeleteAsync(TrainRoute route)
    {
        await InitAsync();
        await _db.DeleteAsync(route);
        await _db.InsertAsync(new SyncQueueItem
        {
            EntityType = nameof(TrainRoute),
            EntityId = route.Id,
            Operation = "DELETE",
            CreatedAtUtc = DateTime.UtcNow
        });
    }

    public async Task<List<SyncQueueItem>> GetPendingSyncItemsAsync()
    {
        await InitAsync();
        return await _db.Table<SyncQueueItem>().ToListAsync();
    }

    public Task CloseAsync() => _db.CloseAsync();
}
