using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TrainRepository _repository;
    private readonly ISessionService _session;
    private readonly IAuthService _authService;

    public ObservableCollection<TrainRoute> Routes { get; } = new();

    [ObservableProperty]
    private string currentUserBanner = string.Empty;

    [ObservableProperty]
    private string newNumber = string.Empty;

    [ObservableProperty]
    private string newDirection = string.Empty;

    // 3. Властивість для приховування елементів UI залежно від ролі Адміністратора
    public bool IsAdminPanelVisible => _session.IsInRole(UserRole.Administrator);

    public MainViewModel(TrainRepository repository, ISessionService session, IAuthService authService)
    {
        _repository = repository;
        _session = session;
        _authService = authService;
    }

    public async Task RefreshStateAsync()
    {
        CurrentUserBanner = $"Користувач: {_session.CurrentUserName} | Роль: {_session.CurrentRole}";
        OnPropertyChanged(nameof(IsAdminPanelVisible));

        var items = await _repository.GetRoutesAsync();
        Routes.Clear();
        foreach (var item in items)
            Routes.Add(item);
    }

    [RelayCommand]
    private async Task AddRouteAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNumber) || string.IsNullOrWhiteSpace(NewDirection))
            return;

        var route = new TrainRoute { Number = NewNumber, Direction = NewDirection };
        await _repository.AddRouteAsync(route);
        Routes.Add(route);
        NewNumber = string.Empty;
        NewDirection = string.Empty;
    }

    [RelayCommand]
    private async Task ManageUsersAsync()
    {
        if (!_session.IsInRole(UserRole.Administrator))
        {
            await Shell.Current.DisplayAlert("Доступ заборонено", "Керування користувачами доступне лише адміністратору.", "ОК");
            return;
        }

        await Shell.Current.DisplayAlert("Керування користувачами", "Відкрито панель адміністратора (admin, dispatcher).", "ОК");
    }

    // 4. Авторизація на рівні команди перед виконанням критичної дії (видалення маршруту)
    [RelayCommand]
    private async Task DeleteRouteAsync(TrainRoute? route)
    {
        if (route is null)
            return;

        if (!_session.IsInRole(UserRole.Administrator))
        {
            await Shell.Current.DisplayAlert(
                "Доступ заборонено",
                "Видалення маршрутів доступне лише користувачу з роллю «Адміністратор».",
                "ОК");
            return;
        }

        await _repository.DeleteAsync(route);
        Routes.Remove(route);
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
