namespace RailwayErp.MvvmDemo.Services;

public interface IPermissionService
{
    Task<bool> EnsureAsync<TPermission>(string rationaleMessage)
        where TPermission : Permissions.BasePermission, new();
}
