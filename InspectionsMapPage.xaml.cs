using RailwayErp.MvvmDemo.ViewModels;

namespace RailwayErp.MvvmDemo.Views;

public partial class InspectionsMapPage : ContentPage
{
    private readonly InspectionsMapViewModel _viewModel;

    public InspectionsMapPage(InspectionsMapViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPinsAsync();
    }
}
