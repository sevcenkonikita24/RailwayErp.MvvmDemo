using Microsoft.Extensions.Logging;
using SQLite;
using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

// 3. Репозиторій SQLite для збереження актів огляду вагона (з Лабораторної роботи №4)
public class SqliteInspectionRepository : IInspectionRepository
{
    private readonly SQLiteAsyncConnection _db;
    private readonly ILogger<SqliteInspectionRepository> _logger;
    private bool _initialized;

    public SqliteInspectionRepository(ILogger<SqliteInspectionRepository> logger)
    {
        _logger = logger;
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "railway_inspections.db3");
        _db = new SQLiteAsyncConnection(dbPath);
    }

    private async Task InitAsync()
    {
        if (_initialized) return;
        await _db.CreateTableAsync<WagonInspection>();

        if (await _db.Table<WagonInspection>().CountAsync() == 0)
        {
            await _db.InsertAllAsync(new[]
            {
                new WagonInspection
                {
                    WagonNumber = "24589120",
                    InspectionDate = DateTime.Now.AddHours(-3),
                    DefectDescription = "Знос гальмівної колодки візка №2",
                    Latitude = 50.4409,
                    Longitude = 30.4895,
                    IsSynced = true
                },
                new WagonInspection
                {
                    WagonNumber = "51904318",
                    InspectionDate = DateTime.Now.AddHours(-1),
                    DefectDescription = "Пошкодження запірного механізму люка",
                    Latitude = 49.8397,
                    Longitude = 24.0297,
                    IsSynced = false
                }
            });
        }

        _initialized = true;
    }

    public async Task<List<WagonInspection>> GetAllAsync()
    {
        await InitAsync();
        return await _db.Table<WagonInspection>()
            .OrderByDescending(x => x.InspectionDate)
            .ToListAsync();
    }

    public async Task<WagonInspection?> GetByIdAsync(int id)
    {
        await InitAsync();
        return await _db.Table<WagonInspection>().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task SaveAsync(WagonInspection inspection)
    {
        await InitAsync();
        if (inspection.Id == 0)
            await _db.InsertAsync(inspection);
        else
            await _db.UpdateAsync(inspection);

        _logger.LogInformation("Акт огляду вагона №{WagonNumber} збережено у SQLite.", inspection.WagonNumber);
    }

    public async Task<int> SyncPendingAsync()
    {
        await InitAsync();
        var pending = await _db.Table<WagonInspection>().Where(x => !x.IsSynced).ToListAsync();
        foreach (var item in pending)
        {
            item.IsSynced = true;
            await _db.UpdateAsync(item);
        }

        if (pending.Count > 0)
            _logger.LogInformation("Синхронізовано {Count} офлайн-актів огляду із сервером.", pending.Count);

        return pending.Count;
    }
}
