using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

// 2. Сервіс сесії (зареєстрований як Singleton у DI)
public class SessionService : ISessionService
{
    public UserRole? CurrentRole { get; private set; }
    public string CurrentUserName { get; private set; } = string.Empty;

    public void StartSession(string userName, UserRole role)
    {
        CurrentUserName = userName;
        CurrentRole = role;
    }

    public void EndSession()
    {
        CurrentUserName = string.Empty;
        CurrentRole = null;
    }

    public bool IsInRole(UserRole role) => CurrentRole == role;
}
