using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using RailwayErp.MvvmDemo.Services;
using RailwayErp.MvvmDemo.ViewModels;
using Serilog;

namespace RailwayErp.MvvmDemo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // 1. Налаштування Serilog (Консоль/Debug + Файл із щоденною ротацією та лімітом 7 файлів)
        string logPath = Path.Combine(FileSystem.AppDataDirectory, "logs", "app-.log");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.Debug()
            .WriteTo.File(
                path: logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                shared: true)
            .CreateLogger();

        builder.Logging.AddSerilog(Log.Logger, dispose: true);

        // 5. Підключення сервісу автоматичного збору крашів та аналітики (App Center)
        AppCenter.Start(
            "windowsdesktop=00000000-0000-0000-0000-000000000000;android=00000000-0000-0000-0000-000000000000",
            typeof(Analytics),
            typeof(Crashes));

        // Реєстрація залежностей DI
        builder.Services.AddSingleton<TrainRepository>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}
