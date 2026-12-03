using RailwayErp.Core.Services;

namespace RailwayErp.App.Services;

public class MauiSettingsService : ISettingsService
{
    public string Get(string key, string defaultValue = "") => Preferences.Default.Get(key, defaultValue);
    public void Set(string key, string value) => Preferences.Default.Set(key, value);
    public void Remove(string key) => Preferences.Default.Remove(key);
}
