using RailwayErp.Core.Services;

namespace RailwayErp.App.Services;

public class MauiDeviceLocationService : IDeviceLocationService
{
    public async Task<GeoCoordinate?> GetCurrentLocationAsync(CancellationToken ct = default)
    {
        var loc = await Geolocation.Default.GetLastKnownLocationAsync();
        return loc is null ? null : new GeoCoordinate(loc.Latitude, loc.Longitude);
    }
}
