using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.Core.Models;
using RailwayErp.Core.Services;

namespace RailwayErp.Core.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly ISessionService _session;
    private readonly ISecureStoreService _secureStore;
    private readonly ISettingsService _settings;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialog;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    public LoginViewModel(
        ISessionService session,
        ISecureStoreService secureStore,
        ISettingsService settings,
        INavigationService navigation,
        IDialogService dialog)
    {
        _session = session;
        _secureStore = secureStore;
        _settings = settings;
        _navigation = navigation;
        _dialog = dialog;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            await _dialog.AlertAsync("Помилка входу", "Введіть логін та пароль.");
            return;
        }

        UserRole? role = null;
        if (Login.Equals("admin", StringComparison.OrdinalIgnoreCase) && Password == "admin123")
            role = UserRole.Administrator;
        else if (Login.Equals("dispatcher", StringComparison.OrdinalIgnoreCase) && Password == "disp123")
            role = UserRole.Dispatcher;

        if (role is null)
        {
            await _dialog.AlertAsync("Помилка входу", "Невірний логін або пароль.");
            return;
        }

        await _secureStore.SetAsync("auth_token", $"jwt_{Login}_{Guid.NewGuid():N}");
        _settings.Set("last_user", Login);
        _session.StartSession(Login, role.Value);

        await _navigation.GoToAsync("//RoutesPage");
    }
}
