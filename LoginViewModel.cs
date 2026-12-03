using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool hasError;

    [ObservableProperty]
    private bool canUseBiometrics;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task InitializeAsync()
    {
        CanUseBiometrics = await _authService.HasSavedTokenAsync();
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        HasError = false;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введіть логін та пароль.";
            HasError = true;
            return;
        }

        bool success = await _authService.LoginAsync(Login, Password);
        if (!success)
        {
            ErrorMessage = "Невірний логін або пароль (спробуйте admin/admin123 або dispatcher/disp123).";
            HasError = true;
            return;
        }

        Password = string.Empty;
        await Shell.Current.GoToAsync("//MainPage");
    }

    [RelayCommand]
    private async Task LoginBiometricAsync()
    {
        HasError = false;
        bool success = await _authService.LoginWithBiometricsAsync();
        if (!success)
        {
            ErrorMessage = "Біометрична автентифікація не пройдена або токен відсутній.";
            HasError = true;
            return;
        }

        await Shell.Current.GoToAsync("//MainPage");
    }
}
