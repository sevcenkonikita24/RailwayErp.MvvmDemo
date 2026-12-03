using RailwayErp.App.Views;

namespace RailwayErp.App;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("route/edit", typeof(TrainRouteEditPage));
    }
}
