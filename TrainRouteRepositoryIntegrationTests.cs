using FluentAssertions;
using RailwayErp.Core.Models;
using RailwayErp.Core.Repositories;
using Xunit;

namespace RailwayErp.Core.Tests;

public class TrainRouteRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"railway_test_{Guid.NewGuid():N}.db3");

    private TrainRouteRepository _repo = null!;

    public async Task InitializeAsync()
    {
        _repo = new TrainRouteRepository(_dbPath);
        await _repo.InitAsync();
    }

    public async Task DisposeAsync()
    {
        await _repo.CloseAsync();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }

    [Fact]
    public async Task FullCrudCycle_AndSyncQueue_WorksOnRealSqliteDatabase()
    {
        // 1. Create
        var route = new TrainRoute
        {
            Name = "Київ — Львів",
            Origin = "Київ",
            Destination = "Львів"
        };
        await _repo.SaveAsync(route);
        route.Id.Should().BeGreaterThan(0);

        // 2. Read
        var loaded = await _repo.GetByIdAsync(route.Id);
        loaded.Should().NotBeNull();
        loaded!.Destination.Should().Be("Львів");

        // 3. Update
        loaded.Destination = "Івано-Франківськ";
        await _repo.SaveAsync(loaded);
        var updated = await _repo.GetByIdAsync(route.Id);
        updated!.Destination.Should().Be("Івано-Франківськ");

        // 4. Delete
        await _repo.DeleteAsync(updated);
        var afterDelete = await _repo.GetByIdAsync(route.Id);
        afterDelete.Should().BeNull();

        // 5. Verify SyncQueue recorded CREATE, UPDATE, DELETE operations
        var queue = await _repo.GetPendingSyncItemsAsync();
        queue.Select(q => q.Operation).Should().ContainInOrder("CREATE", "UPDATE", "DELETE");
    }
}
