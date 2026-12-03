using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RailwayErp.Core.Models;
using RailwayErp.Core.Repositories;
using RailwayErp.Core.Services;

namespace RailwayErp.Core.ViewModels;

public partial class TrainRouteListViewModel : ObservableObject
{
    private readonly ITrainRouteRepository _repo;
    private readonly ISessionService _session;
    private readonly IDialogService _dialog;
    private readonly INavigationService _navigation;
    private readonly ILogger<TrainRouteListViewModel> _logger;

    public ObservableCollection<TrainRoute> Routes { get; } = new();

    public bool IsAdmin => _session.IsInRole(UserRole.Administrator);

    public TrainRouteListViewModel(
        ITrainRouteRepository repo,
        ISessionService session,
        IDialogService dialog,
        INavigationService navigation,
        ILogger<TrainRouteListViewModel> logger)
    {
        _repo = repo;
        _session = session;
        _dialog = dialog;
        _navigation = navigation;
        _logger = logger;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var items = await _repo.GetAllAsync();
            Routes.Clear();
            foreach (var item in items)
                Routes.Add(item);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка завантаження маршрутів із репозиторію.");
            await _dialog.AlertAsync("Помилка", "Не вдалося завантажити список маршрутів.");
        }
    }

    [RelayCommand]
    private async Task OpenDetailsAsync(TrainRoute? route)
    {
        if (route is null) return;
        await _navigation.GoToAsync("route/edit", new Dictionary<string, object>
        {
            ["id"] = route.Id
        });
    }

    [RelayCommand]
    private async Task CreateNewAsync()
    {
        await _navigation.GoToAsync("route/edit");
    }

    [RelayCommand]
    private async Task DeleteRouteAsync(TrainRoute? route)
    {
        if (route is null) return;

        if (!_session.IsInRole(UserRole.Administrator))
        {
            await _dialog.AlertAsync("Доступ заборонено", "Видалення маршрутів доступне лише адміністратору.");
            return;
        }

        await _repo.DeleteAsync(route);
        Routes.Remove(route);
    }
}
