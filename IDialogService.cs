namespace RailwayErp.Core.Services;

public interface IDialogService
{
    Task AlertAsync(string title, string message, string cancel = "ОК");
}
