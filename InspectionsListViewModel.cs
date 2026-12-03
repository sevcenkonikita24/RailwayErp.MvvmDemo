using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class InspectionsListViewModel : ObservableObject
{
    private readonly IInspectionRepository _repository;
    private readonly IConnectivitySyncService _connectivitySync;

    public ObservableCollection<WagonInspection> Inspections { get; } = new();

    [ObservableProperty]
    private string networkStatusBanner = string.Empty;

    [ObservableProperty]
    private bool isOnline;

    public InspectionsListViewModel(
        IInspectionRepository repository,
        IConnectivitySyncService connectivitySync)
    {
        _repository = repository;
        _connectivitySync = connectivitySync;

        IsOnline = _connectivitySync.IsOnline;
        NetworkStatusBanner = _connectivitySync.StatusText;
        _connectivitySync.StatusChanged += (_, text) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsOnline = _connectivitySync.IsOnline;
                NetworkStatusBanner = text;
            });
        };
    }

    public async Task LoadAsync()
    {
        var items = await _repository.GetAllAsync();
        Inspections.Clear();
        foreach (var item in items)
            Inspections.Add(item);
    }

    [RelayCommand]
    private async Task OpenDetailsAsync(WagonInspection? inspection)
    {
        if (inspection is null) return;
        await Shell.Current.GoToAsync($"inspection/details?id={inspection.Id}");
    }

    [RelayCommand]
    private async Task OpenNewIncidentAsync()
    {
        await Shell.Current.GoToAsync("incident/new");
    }
}
