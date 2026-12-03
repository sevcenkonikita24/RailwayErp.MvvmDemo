using RailwayErp.Core.Models;

namespace RailwayErp.Core.Services;

public interface ISessionService
{
    UserRole? CurrentRole { get; }
    string CurrentUser { get; }
    void StartSession(string user, UserRole role);
    void EndSession();
    bool IsInRole(UserRole role);
}
