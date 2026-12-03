using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

public interface ISessionService
{
    UserRole? CurrentRole { get; }
    string CurrentUserName { get; }
    void StartSession(string userName, UserRole role);
    void EndSession();
    bool IsInRole(UserRole role);
}
