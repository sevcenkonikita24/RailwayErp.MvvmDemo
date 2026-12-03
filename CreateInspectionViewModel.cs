using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using RailwayErp.MvvmDemo.Models;
using RailwayErp.MvvmDemo.Services;

namespace RailwayErp.MvvmDemo.ViewModels;

public partial class CreateInspectionViewModel : ObservableObject
{
    private readonly IMediaPicker _mediaPicker;
    private readonly IPermissionService _permissions;
    private readonly IDeviceLocationService _locationService;
    private readonly IInspectionRepository _repository;
    private readonly IConnectivitySyncService _connectivitySync;
    private readonly ILogger<CreateInspectionViewModel> _logger;

    [ObservableProperty]
    private string wagonNumber = string.Empty;

    [ObservableProperty]
    private string defectDescription = string.Empty;

    [ObservableProperty]
    private string photoPath = string.Empty;

    [ObservableProperty]
    private bool hasPhoto;

    [ObservableProperty]
    private double? latitude;

    [ObservableProperty]
    private double? longitude;

    [ObservableProperty]
    private string coordinatesText = "Координати ще не визначено";

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public CreateInspectionViewModel(
        IMediaPicker mediaPicker,
        IPermissionService permissions,
        IDeviceLocationService locationService,
        IInspectionRepository repository,
        IConnectivitySyncService connectivitySync,
        ILogger<CreateInspectionViewModel> logger)
    {
        _mediaPicker = mediaPicker;
        _permissions = permissions;
        _locationService = locationService;
        _repository = repository;
        _connectivitySync = connectivitySync;
        _logger = logger;
    }

    // 2, 4. Зйомка фото камерою з копіюванням у AppDataDirectory та обробкою нештатних ситуацій
    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            if (!_mediaPicker.IsCaptureSupported)
            {
                _logger.LogWarning("Камера не підтримується на пристрої (IsCaptureSupported == false).");
                StatusMessage = "Камера недоступна на цьому пристрої. Скористайтесь вибором з галереї.";
                await Shell.Current.DisplayAlert("Камера недоступна", StatusMessage, "ОК");
                return;
            }

            if (!await _permissions.EnsureAsync<Permissions.Camera>(
                "Дозвіл на камеру потрібен для фотофіксації дефектів вагона."))
            {
                StatusMessage = "Зйомку скасовано: користувач відмовив у доступі до камери.";
                await Shell.Current.DisplayAlert("Немає дозволу", StatusMessage, "ОК");
                return;
            }

            var photo = await _mediaPicker.CapturePhotoAsync();
            if (photo is null)
            {
                _logger.LogInformation("Користувач скасував зйомку фото.");
                StatusMessage = "Зйомку скасовано користувачем.";
                return;
            }

            await SavePhotoToAppDataAsync(photo);
        }
        catch (FeatureNotSupportedException ex)
        {
            _logger.LogError(ex, "FeatureNotSupportedException під час запуску камери.");
            StatusMessage = "Камера не підтримується цим пристроєм.";
            await Shell.Current.DisplayAlert("Помилка обладнання", StatusMessage, "ОК");
        }
        catch (PermissionException ex)
        {
            _logger.LogWarning(ex, "PermissionException під час роботи з камерою.");
            StatusMessage = "Відсутній дозвіл на використання камери.";
            await Shell.Current.DisplayAlert("Немає дозволу", StatusMessage, "ОК");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Непередбачена помилка при фотофіксації.");
            StatusMessage = "Не вдалося зберегти фотографію.";
        }
    }

    // 2. Альтернативний вибір фото з галереї (PickPhotoAsync)
    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            var photo = await _mediaPicker.PickPhotoAsync();
            if (photo is null)
            {
                _logger.LogInformation("Користувач скасував вибір фото з галереї.");
                StatusMessage = "Вибір зображення скасовано.";
                return;
            }

            await SavePhotoToAppDataAsync(photo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при виборі зображення з галереї.");
            StatusMessage = "Не вдалося завантажити фото з галереї.";
        }
    }

    private async Task SavePhotoToAppDataAsync(FileResult photo)
    {
        var safeWagon = string.IsNullOrWhiteSpace(WagonNumber) ? "unknown" : WagonNumber.Trim();
        var target = Path.Combine(
            FileSystem.AppDataDirectory,
            "photos",
            $"wagon_{safeWagon}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        await using var src = await photo.OpenReadAsync();
        await using var dst = File.Create(target);
        await src.CopyToAsync(dst);

        PhotoPath = target;
        HasPhoto = true;
        StatusMessage = "Фото успішно збережено у каталог застосунку.";
        _logger.LogInformation("Фото акта збережено за шляхом: {Path}", target);
    }

    // 3, 4. Визначення поточної геолокації при створенні акта
    [RelayCommand]
    private async Task GetLocationAsync()
    {
        StatusMessage = "Визначення координат...";
        var result = await _locationService.GetCurrentAsync();

        if (result.Status == LocationFetchStatus.Success && result.Location is not null)
        {
            Latitude = result.Location.Latitude;
            Longitude = result.Location.Longitude;
            CoordinatesText = $"Широта: {Latitude:F5}, Довгота: {Longitude:F5}";
            StatusMessage = "Координати успішно отримано.";
            return;
        }

        StatusMessage = result.ErrorMessage ?? "Не вдалося отримати координати.";
        await Shell.Current.DisplayAlert("Геолокація", StatusMessage, "ОК");
    }

    [RelayCommand]
    private async Task SaveInspectionAsync()
    {
        if (string.IsNullOrWhiteSpace(WagonNumber) || string.IsNullOrWhiteSpace(DefectDescription))
        {
            await Shell.Current.DisplayAlert("Валідація", "Вкажіть номер вагона та опис дефекту.", "ОК");
            return;
        }

        var inspection = new WagonInspection
        {
            WagonNumber = WagonNumber.Trim(),
            InspectionDate = DateTime.Now,
            DefectDescription = DefectDescription.Trim(),
            PhotoPath = PhotoPath,
            Latitude = Latitude,
            Longitude = Longitude,
            IsSynced = _connectivitySync.IsOnline
        };

        await _repository.SaveAsync(inspection);

        WagonNumber = string.Empty;
        DefectDescription = string.Empty;
        PhotoPath = string.Empty;
        HasPhoto = false;
        Latitude = null;
        Longitude = null;
        CoordinatesText = "Координати ще не визначено";
        StatusMessage = "Акт огляду збережено.";

        await Shell.Current.GoToAsync("//InspectionsListPage");
    }
}
