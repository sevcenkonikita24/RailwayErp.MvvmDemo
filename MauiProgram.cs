using RailwayErp.App.Services;
using RailwayErp.App.Views;
using RailwayErp.Core.Repositories;
using RailwayErp.Core.Services;
using RailwayErp.Core.ViewModels;

namespace RailwayErp.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "railway_lab8.db3");
        builder.Services.AddSingleton<ITrainRouteRepository>(_ => new TrainRouteRepository(dbPath));
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
        builder.Services.AddSingleton<IDialogService, MauiDialogService>();
        builder.Services.AddSingleton<ISettingsService, MauiSettingsService>();
        builder.Services.AddSingleton<ISecureStoreService, MauiSecureStoreService>();
        builder.Services.AddSingleton<IDeviceLocationService, MauiDeviceLocationService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<TrainRouteListViewModel>();
        builder.Services.AddTransient<TrainRouteListPage>();
        builder.Services.AddTransient<TrainRouteEditViewModel>();
        builder.Services.AddTransient<TrainRouteEditPage>();

        return builder.Build();
    }
}
