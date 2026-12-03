namespace RailwayErp.MvvmDemo.Services;

public interface IConnectivitySyncService
{
    bool IsOnline { get; }
    string StatusText { get; }
    event EventHandler<string>? StatusChanged;
    Task TriggerSyncIfOnlineAsync();
}
