namespace RailwayErp.Core.Services;

public interface ISecureStoreService
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
    void Remove(string key);
}
