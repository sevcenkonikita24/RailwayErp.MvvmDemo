using RailwayErp.Core.ViewModels;

namespace RailwayErp.App.Views;

public partial class TrainRouteEditPage : ContentPage
{
    public TrainRouteEditPage(TrainRouteEditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
