using RailwayErp.Core.Services;

namespace RailwayErp.App.Services;

public class MauiDialogService : IDialogService
{
    public Task AlertAsync(string title, string message, string cancel = "ОК") =>
        Shell.Current.DisplayAlert(title, message, cancel);
}
