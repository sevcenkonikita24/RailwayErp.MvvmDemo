using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

// 1. Сервіс автентифікації з використанням SecureStorage та Certificate Pinning
public class AuthService : IAuthService
{
    private const string TokenKey = "auth_token";
    private const string RoleKey = "auth_role";
    private const string UserKey = "auth_user";

    private readonly ISessionService _sessionService;
    private readonly IPinnedHttpClientFactory _httpClientFactory;
    private readonly IBiometricService _biometricService;

    public AuthService(
        ISessionService sessionService,
        IPinnedHttpClientFactory httpClientFactory,
        IBiometricService biometricService)
    {
        _sessionService = sessionService;
        _httpClientFactory = httpClientFactory;
        _biometricService = biometricService;
    }

    public async Task<bool> LoginAsync(string login, string password)
    {
        // Використання HttpClient із перевіркою сертифіката сервера (Certificate Pinning)
        using var client = _httpClientFactory.CreateClient();

        // Імітація відповіді API сервера з JWT-токеном та роллю користувача
        await Task.Delay(200);
        AuthTokenResponse? response = null;

        if (login.Equals("admin", StringComparison.OrdinalIgnoreCase) && password == "admin123")
        {
            response = new AuthTokenResponse
            {
                AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.admin_payload.signature",
                Role = UserRole.Administrator,
                UserName = "Адміністратор (admin)"
            };
        }
        else if (login.Equals("dispatcher", StringComparison.OrdinalIgnoreCase) && password == "disp123")
        {
            response = new AuthTokenResponse
            {
                AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.dispatcher_payload.signature",
                Role = UserRole.Dispatcher,
                UserName = "Диспетчер (dispatcher)"
            };
        }

        if (response is null)
            return false;

        // Збереження токена та метаданих сесії у захищеному сховищі ОС (SecureStorage)
        await SecureStorage.Default.SetAsync(TokenKey, response.AccessToken);
        await SecureStorage.Default.SetAsync(RoleKey, response.Role.ToString());
        await SecureStorage.Default.SetAsync(UserKey, response.UserName);

        _sessionService.StartSession(response.UserName, response.Role);
        return true;
    }

    // 5. Повторний вхід за біометрією за наявності збереженого токена в SecureStorage
    public async Task<bool> LoginWithBiometricsAsync()
    {
        string? savedToken = await GetTokenAsync();
        if (string.IsNullOrWhiteSpace(savedToken))
            return false;

        bool verified = await _biometricService.AuthenticateAsync("Підтвердіть вхід у RailwayErp за допомогою біометрії");
        if (!verified)
            return false;

        string? savedRoleStr = await SecureStorage.Default.GetAsync(RoleKey);
        string? savedUser = await SecureStorage.Default.GetAsync(UserKey);

        if (Enum.TryParse<UserRole>(savedRoleStr, out var role))
        {
            _sessionService.StartSession(savedUser ?? "Користувач", role);
            return true;
        }

        return false;
    }

    public Task<string?> GetTokenAsync() => SecureStorage.Default.GetAsync(TokenKey);

    public async Task<bool> HasSavedTokenAsync()
    {
        string? token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }

    public void Logout()
    {
        SecureStorage.Default.Remove(TokenKey);
        SecureStorage.Default.Remove(RoleKey);
        SecureStorage.Default.Remove(UserKey);
        _sessionService.EndSession();
    }
}
