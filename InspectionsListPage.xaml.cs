using RailwayErp.MvvmDemo.Services;
using RailwayErp.MvvmDemo.ViewModels;

namespace RailwayErp.MvvmDemo.Views;

public partial class InspectionsListPage : ContentPage
{
    private readonly InspectionsListViewModel _viewModel;
    private readonly IShakeDetectorService _shakeDetector;

    public InspectionsListPage(InspectionsListViewModel viewModel, IShakeDetectorService shakeDetector)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _shakeDetector = shakeDetector;
        BindingContext = viewModel;
    }

    // 6. Запуск акселерометра в OnAppearing та зупинка в OnDisappearing
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _shakeDetector.Start();
        await _viewModel.LoadAsync();
    }

    protected override void OnDisappearing()
    {
        _shakeDetector.Stop();
        base.OnDisappearing();
    }
}
