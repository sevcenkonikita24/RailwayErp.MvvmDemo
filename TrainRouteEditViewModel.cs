using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.Core.Models;
using RailwayErp.Core.Repositories;
using RailwayErp.Core.Services;

namespace RailwayErp.Core.ViewModels;

public partial class TrainRouteEditViewModel : ObservableObject
{
    private readonly ITrainRouteRepository _repo;
    private readonly INavigationService _navigation;
    private readonly IDeviceLocationService _locationService;

    [ObservableProperty]
    private int routeId;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string name = string.Empty;

    [ObservableProperty]
    private string origin = string.Empty;

    [ObservableProperty]
    private string destination = string.Empty;

    [ObservableProperty]
    private string stationCoordinates = string.Empty;

    public TrainRouteEditViewModel(
        ITrainRouteRepository repo,
        INavigationService navigation,
        IDeviceLocationService locationService)
    {
        _repo = repo;
        _navigation = navigation;
        _locationService = locationService;
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        var route = new TrainRoute
        {
            Id = RouteId,
            Name = Name.Trim(),
            Origin = Origin.Trim(),
            Destination = Destination.Trim()
        };

        await _repo.SaveAsync(route);
        await _navigation.GoBackAsync();
    }

    [RelayCommand]
    private async Task AttachCurrentLocationAsync()
    {
        var loc = await _locationService.GetCurrentLocationAsync();
        if (loc is not null)
        {
            StationCoordinates = $"{loc.Latitude:F4}, {loc.Longitude:F4}";
        }
    }
}
