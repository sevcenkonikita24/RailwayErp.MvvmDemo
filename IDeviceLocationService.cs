namespace RailwayErp.MvvmDemo.Services;

public enum LocationFetchStatus
{
    Success,
    PermissionDenied,
    GpsDisabled,
    Unavailable
}

public record LocationFetchResult(LocationFetchStatus Status, Location? Location, string? ErrorMessage = null);

public interface IDeviceLocationService
{
    Task<LocationFetchResult> GetCurrentAsync(CancellationToken ct = default);
}
