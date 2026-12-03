using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

[QueryProperty(nameof(InspectionId), "id")]
public partial class InspectionDetailsViewModel : ObservableObject
{
    private readonly IInspectionRepository _repository;
    private readonly IMap _map;

    [ObservableProperty]
    private int inspectionId;

    [ObservableProperty]
    private WagonInspection? inspection;

    [ObservableProperty]
    private bool hasPhoto;

    [ObservableProperty]
    private string locationSummary = "Координати не зафіксовано";

    public InspectionDetailsViewModel(IInspectionRepository repository, IMap map)
    {
        _repository = repository;
        _map = map;
    }

    partial void OnInspectionIdChanged(int value)
    {
        _ = LoadAsync(value);
    }

    private async Task LoadAsync(int id)
    {
        Inspection = await _repository.GetByIdAsync(id);
        if (Inspection is null) return;

        HasPhoto = !string.IsNullOrWhiteSpace(Inspection.PhotoPath) && File.Exists(Inspection.PhotoPath);
        LocationSummary = Inspection.Latitude.HasValue && Inspection.Longitude.HasValue
            ? $"Широта: {Inspection.Latitude:F5}, Довгота: {Inspection.Longitude:F5}"
            : "Координати не вказані";
    }

    [RelayCommand]
    private async Task OpenInExternalMapAsync()
    {
        if (Inspection?.Latitude is null || Inspection?.Longitude is null)
        {
            await Shell.Current.DisplayAlert("Карта", "Для цього акта координати відсутні.", "ОК");
            return;
        }

        var location = new Location(Inspection.Latitude.Value, Inspection.Longitude.Value);
        await _map.OpenAsync(location, new MapLaunchOptions
        {
            Name = $"Огляд вагона №{Inspection.WagonNumber}"
        });
    }
}
