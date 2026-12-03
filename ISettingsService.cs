namespace RailwayErp.Core.Services;

public interface ISettingsService
{
    string Get(string key, string defaultValue = "");
    void Set(string key, string value);
    void Remove(string key);
}
