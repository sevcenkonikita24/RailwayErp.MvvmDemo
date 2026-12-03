using Microsoft.Extensions.Logging;
using Serilog;
using RailwayErp.MvvmDemo.Services;
using RailwayErp.MvvmDemo.ViewModels;
using RailwayErp.MvvmDemo.Views;

namespace RailwayErp.MvvmDemo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var logDir = Path.Combine(FileSystem.AppDataDirectory, "logs");
        Directory.CreateDirectory(logDir);
        var logPath = Path.Combine(logDir, "railway-.log");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Debug()
            .WriteTo.File(logPath, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
            .CreateLogger();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMaps();

        builder.Logging.ClearProviders();
        builder.Logging.AddSerilog(dispose: true);

        // 1. Реєстрація апаратних сервісів MAUI Essentials та власних сервісів у DI
        builder.Services.AddSingleton<IMediaPicker>(MediaPicker.Default);
        builder.Services.AddSingleton<IGeolocation>(Geolocation.Default);
        builder.Services.AddSingleton<IAccelerometer>(Accelerometer.Default);
        builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
        builder.Services.AddSingleton<IMap>(Map.Default);

        builder.Services.AddSingleton<IPermissionService, PermissionService>();
        builder.Services.AddSingleton<IDeviceLocationService, DeviceLocationService>();
        builder.Services.AddSingleton<IShakeDetectorService, ShakeDetectorService>();
        builder.Services.AddSingleton<IConnectivitySyncService, ConnectivitySyncService>();
        builder.Services.AddSingleton<IInspectionRepository, SqliteInspectionRepository>();

        // ViewModels та сторінки
        builder.Services.AddTransient<InspectionsListViewModel>();
        builder.Services.AddTransient<InspectionsListPage>();
        builder.Services.AddTransient<CreateInspectionViewModel>();
        builder.Services.AddTransient<CreateInspectionPage>();
        builder.Services.AddTransient<InspectionDetailsViewModel>();
        builder.Services.AddTransient<InspectionDetailsPage>();
        builder.Services.AddTransient<InspectionsMapViewModel>();
        builder.Services.AddTransient<InspectionsMapPage>();
        builder.Services.AddTransient<NewIncidentViewModel>();
        builder.Services.AddTransient<NewIncidentPage>();

        return builder.Build();
    }
}
