using RailwayErp.Core.ViewModels;

namespace RailwayErp.App.Views;

public partial class TrainRouteListPage : ContentPage
{
    private readonly TrainRouteListViewModel _vm;

    public TrainRouteListPage(TrainRouteListViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }
}
