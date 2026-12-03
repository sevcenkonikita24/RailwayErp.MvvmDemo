using Microsoft.Extensions.Logging;

namespace RailwayErp.MvvmDemo.Services;

// 6. Керування акселерометром (ShakeDetected) із коректним запуском та зупинкою
public class ShakeDetectorService : IShakeDetectorService
{
    private readonly IAccelerometer _accelerometer;
    private readonly ILogger<ShakeDetectorService> _logger;

    public ShakeDetectorService(IAccelerometer accelerometer, ILogger<ShakeDetectorService> logger)
    {
        _accelerometer = accelerometer;
        _logger = logger;
    }

    public void Start()
    {
        if (!_accelerometer.IsSupported)
        {
            _logger.LogWarning("Акселерометр не підтримується на поточному пристрої.");
            return;
        }

        if (_accelerometer.IsMonitoring)
            return;

        _accelerometer.ShakeDetected += OnShakeDetected;
        _accelerometer.Start(SensorSpeed.Game);
        _logger.LogInformation("Моніторинг акселерометра (ShakeDetected) запущено.");
    }

    public void Stop()
    {
        if (!_accelerometer.IsMonitoring)
            return;

        _accelerometer.ShakeDetected -= OnShakeDetected;
        _accelerometer.Stop();
        _logger.LogInformation("Моніторинг акселерометра зупинено.");
    }

    private void OnShakeDetected(object? sender, EventArgs e)
    {
        _logger.LogInformation("Зафіксовано струшування пристрою — відкриття форми нового інциденту.");
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Shell.Current.GoToAsync("incident/new");
        });
    }
}
