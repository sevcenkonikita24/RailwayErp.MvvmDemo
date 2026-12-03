using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

// 5. Карта з маркерами актів огляду та альтернатива для Windows через Map.Default.OpenAsync
public partial class InspectionsMapViewModel : ObservableObject
{
    private readonly IInspectionRepository _repository;
    private readonly IMap _map;

    public ObservableCollection<InspectionPinItem> InspectionPins { get; } = new();

    [ObservableProperty]
    private InspectionPinItem? selectedPin;

    public bool IsWindowsPlatform => DeviceInfo.Platform == DevicePlatform.WinUI;
    public bool IsMobileMapSupported => !IsWindowsPlatform;

    public InspectionsMapViewModel(IInspectionRepository repository, IMap map)
    {
        _repository = repository;
        _map = map;
    }

    public async Task LoadPinsAsync()
    {
        var items = await _repository.GetAllAsync();
        InspectionPins.Clear();

        foreach (var item in items.Where(x => x.Latitude.HasValue && x.Longitude.HasValue))
        {
            InspectionPins.Add(new InspectionPinItem
            {
                InspectionId = item.Id,
                WagonNumber = $"Вагон №{item.WagonNumber}",
                Description = item.DefectDescription,
                Location = new Location(item.Latitude!.Value, item.Longitude!.Value)
            });
        }

        SelectedPin = InspectionPins.FirstOrDefault();
    }

    [RelayCommand]
    private async Task OpenSelectedInExternalMapAsync()
    {
        if (SelectedPin is null)
        {
            await Shell.Current.DisplayAlert("Карта", "Оберіть акт огляду зі списку.", "ОК");
            return;
        }

        await _map.OpenAsync(SelectedPin.Location, new MapLaunchOptions
        {
            Name = SelectedPin.WagonNumber,
            NavigationMode = NavigationMode.None
        });
    }
}
