using Microsoft.Extensions.Logging;

namespace RailwayErp.MvvmDemo.Services;

// 3, 4. Інкапсуляція IGeolocation з обробкою відмови в дозволі, вимкненого GPS та відсутності сенсора
public class DeviceLocationService : IDeviceLocationService
{
    private readonly IGeolocation _geolocation;
    private readonly IPermissionService _permissions;
    private readonly ILogger<DeviceLocationService> _logger;

    public DeviceLocationService(
        IGeolocation geolocation,
        IPermissionService permissions,
        ILogger<DeviceLocationService> logger)
    {
        _geolocation = geolocation;
        _permissions = permissions;
        _logger = logger;
    }

    public async Task<LocationFetchResult> GetCurrentAsync(CancellationToken ct = default)
    {
        bool granted = await _permissions.EnsureAsync<Permissions.LocationWhenInUse>(
            "Дозвіл на геолокацію потрібен для фіксації координат місця огляду вагона.");

        if (!granted)
        {
            return new LocationFetchResult(
                LocationFetchStatus.PermissionDenied,
                null,
                "Доступ до геолокації відхилено користувачем.");
        }

        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await _geolocation.GetLocationAsync(request, ct)
                           ?? await _geolocation.GetLastKnownLocationAsync();

            if (location is null)
            {
                _logger.LogWarning("Не вдалося визначити координати: GPS повернув порожнє значення.");
                return new LocationFetchResult(
                    LocationFetchStatus.Unavailable,
                    null,
                    "Не вдалося отримати поточні координати. Перевірте сигнал GPS.");
            }

            _logger.LogInformation("Отримано координати огляду: {Lat}, {Lon}", location.Latitude, location.Longitude);
            return new LocationFetchResult(LocationFetchStatus.Success, location);
        }
        catch (FeatureNotEnabledException ex)
        {
            _logger.LogWarning(ex, "Спроба отримати геолокацію при вимкненому GPS.");
            return new LocationFetchResult(
                LocationFetchStatus.GpsDisabled,
                null,
                "Геолокація (GPS) вимкнена у налаштуваннях пристрою.");
        }
        catch (FeatureNotSupportedException ex)
        {
            _logger.LogError(ex, "Модуль геолокації не підтримується на цьому пристрої.");
            return new LocationFetchResult(
                LocationFetchStatus.Unavailable,
                null,
                "Пристрій не підтримує визначення геолокації.");
        }
        catch (PermissionException ex)
        {
            _logger.LogWarning(ex, "Виняток PermissionException при зверненні до IGeolocation.");
            return new LocationFetchResult(
                LocationFetchStatus.PermissionDenied,
                null,
                "Немає дозволу на використання геолокації.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Непередбачена помилка при визначенні координат.");
            return new LocationFetchResult(
                LocationFetchStatus.Unavailable,
                null,
                "Помилка визначення координат пристрою.");
        }
    }
}
