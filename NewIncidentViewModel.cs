using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class NewIncidentViewModel : ObservableObject
{
    private readonly ILogger<NewIncidentViewModel> _logger;

    [ObservableProperty]
    private string incidentTitle = string.Empty;

    [ObservableProperty]
    private string details = string.Empty;

    public NewIncidentViewModel(ILogger<NewIncidentViewModel> logger)
    {
        _logger = logger;
    }

    [RelayCommand]
    private async Task SubmitIncidentAsync()
    {
        if (string.IsNullOrWhiteSpace(IncidentTitle))
        {
            await Shell.Current.DisplayAlert("Увага", "Введіть короткий опис інциденту.", "ОК");
            return;
        }

        _logger.LogWarning("Зареєстровано терміновий інцидент (через ShakeDetected): {Title} — {Details}", IncidentTitle, Details);
        await Shell.Current.DisplayAlert("Інцидент зафіксовано", "Повідомлення передано диспетчеру.", "ОК");
        await Shell.Current.GoToAsync("..");
    }
}
