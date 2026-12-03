using RailwayErp.Core.Models;

namespace RailwayErp.Core.Services;

public class SessionService : ISessionService
{
    public UserRole? CurrentRole { get; private set; }
    public string CurrentUser { get; private set; } = string.Empty;

    public void StartSession(string user, UserRole role)
    {
        CurrentUser = user;
        CurrentRole = role;
    }

    public void EndSession()
    {
        CurrentUser = string.Empty;
        CurrentRole = null;
    }

    public bool IsInRole(UserRole role) => CurrentRole == role;
}
