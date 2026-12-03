namespace RailwayErp.Core.Services;

public record GeoCoordinate(double Latitude, double Longitude);

public interface IDeviceLocationService
{
    Task<GeoCoordinate?> GetCurrentLocationAsync(CancellationToken ct = default);
}
