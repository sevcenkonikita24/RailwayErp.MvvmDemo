using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AppCenter.Crashes;
using Microsoft.Extensions.Logging;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TrainRepository _repository;
    private readonly ILogger<MainViewModel> _logger;

    public ObservableCollection<TrainRoute> Routes { get; } = new();

    [ObservableProperty]
    private string newNumber = string.Empty;

    [ObservableProperty]
    private string newDirection = string.Empty;

    public MainViewModel(TrainRepository repository, ILogger<MainViewModel> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [RelayCommand]
    private async Task LoadRoutesAsync()
    {
        _logger.LogInformation("ViewModel: ініційовано завантаження списку маршрутів");
        var list = await _repository.GetRoutesAsync();
        Routes.Clear();
        foreach (var item in list)
            Routes.Add(item);
    }

    [RelayCommand]
    private async Task SaveRouteAsync()
    {
        var route = new TrainRoute { Number = NewNumber, Direction = NewDirection };
        if (await _repository.AddRouteAsync(route))
        {
            Routes.Add(route);
            NewNumber = string.Empty;
            NewDirection = string.Empty;
        }
    }

    // 4. Моделювання необробленого винятку у фоновому Task
    [RelayCommand]
    private void SimulateTaskException()
    {
        _logger.LogWarning("Моделювання необробленого винятку у фоновій задачі (Task)...");
        Task.Run(() => throw new InvalidOperationException("Тестовий необроблений виняток у фоновому Task!"));
        Task.Delay(1000).ContinueWith(_ =>
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        });
    }

    // 4. Моделювання фатального необробленого винятку AppDomain
    [RelayCommand]
    private void SimulateFatalCrash()
    {
        _logger.LogWarning("Моделювання фатального крашу в AppDomain...");
        new Thread(() => throw new Exception("Критичний збій AppDomain для перевірки глобального обробника!")).Start();
    }

    // 5. Виклик штучного крашу для сервісу збору крашів (App Center Crashes)
    [RelayCommand]
    private void TriggerTestCrashService()
    {
        _logger.LogError("Виклик штучного крашу через Crashes.GenerateTestCrash()");
        Crashes.GenerateTestCrash();
    }
}
