using Plugin.Fingerprint;
using RailwayErp.MvvmDemo.Services;
using RailwayErp.MvvmDemo.ViewModels;
using RailwayErp.MvvmDemo.Views;

namespace RailwayErp.MvvmDemo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // 2. Реєстрація сервісу сесії як Singleton та сервісів безпеки
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<IPinnedHttpClientFactory, PinnedHttpClientFactory>();
        builder.Services.AddSingleton<IBiometricService, BiometricService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<TrainRepository>();

        // Реєстрація ViewModel та сторінок
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}
