using Serilog;

namespace RailwayErp.MvvmDemo;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        SetupGlobalExceptionHandling();
        MainPage = new AppShell();
    }

    // 3. Глобальна обробка необроблених винятків
    private static void SetupGlobalExceptionHandling()
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            Log.Fatal(ex, "Необроблений виняток у AppDomain (IsTerminating: {IsTerminating})", args.IsTerminating);
            Log.CloseAndFlush();
        };

        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
            Log.Error(args.Exception, "Необроблений виняток у фоновому Task");
            args.SetObserved();
        };
    }
}
