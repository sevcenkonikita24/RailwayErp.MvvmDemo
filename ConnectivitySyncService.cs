using Microsoft.Extensions.Logging;

namespace RailwayErp.MvvmDemo.Services;

// 6. Індикатор стану мережі на основі IConnectivity та автосинхронізація при появі з'єднання
public class ConnectivitySyncService : IConnectivitySyncService
{
    private readonly IConnectivity _connectivity;
    private readonly IInspectionRepository _repository;
    private readonly ILogger<ConnectivitySyncService> _logger;

    public bool IsOnline => _connectivity.NetworkAccess == NetworkAccess.Internet;

    public string StatusText => IsOnline
        ? $"Онлайн ({string.Join(", ", _connectivity.ConnectionProfiles)})"
        : "Офлайн-режим (зміни зберігаються локально)";

    public event EventHandler<string>? StatusChanged;

    public ConnectivitySyncService(
        IConnectivity connectivity,
        IInspectionRepository repository,
        ILogger<ConnectivitySyncService> logger)
    {
        _connectivity = connectivity;
        _repository = repository;
        _logger = logger;

        _connectivity.ConnectivityChanged += OnConnectivityChanged;
    }

    private async void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        _logger.LogInformation("Зміна стану мережі: {Access}", e.NetworkAccess);
        StatusChanged?.Invoke(this, StatusText);

        if (e.NetworkAccess == NetworkAccess.Internet)
        {
            await TriggerSyncIfOnlineAsync();
        }
    }

    public async Task TriggerSyncIfOnlineAsync()
    {
        if (!IsOnline) return;
        int synced = await _repository.SyncPendingAsync();
        if (synced > 0)
        {
            StatusChanged?.Invoke(this, $"Онлайн • Синхронізовано актів: {synced}");
        }
    }
}
