using Microsoft.Extensions.Logging;

namespace RailwayErp.MvvmDemo.Services;

// 1. Сервіс перевірки та запиту дозволів під час виконання з поясненням (rationale) та логуванням
public class PermissionService : IPermissionService
{
    private readonly ILogger<PermissionService> _logger;

    public PermissionService(ILogger<PermissionService> logger)
    {
        _logger = logger;
    }

    public async Task<bool> EnsureAsync<TPermission>(string rationaleMessage)
        where TPermission : Permissions.BasePermission, new()
    {
        var permissionName = typeof(TPermission).Name;
        var status = await Permissions.CheckStatusAsync<TPermission>();

        if (status == PermissionStatus.Granted)
            return true;

        if (Permissions.ShouldShowRationale<TPermission>())
        {
            await Shell.Current.DisplayAlert("Потрібен дозвіл", rationaleMessage, "ОК");
        }

        status = await Permissions.RequestAsync<TPermission>();
        if (status != PermissionStatus.Granted)
        {
            _logger.LogWarning("Користувач відмовив у наданні дозволу {PermissionName}. Статус: {Status}", permissionName, status);
            return false;
        }

        _logger.LogInformation("Дозвіл {PermissionName} успішно надано.", permissionName);
        return true;
    }
}
