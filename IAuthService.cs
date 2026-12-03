namespace RailwayErp.MvvmDemo.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string login, string password);
    Task<bool> LoginWithBiometricsAsync();
    Task<string?> GetTokenAsync();
    Task<bool> HasSavedTokenAsync();
    void Logout();
}
