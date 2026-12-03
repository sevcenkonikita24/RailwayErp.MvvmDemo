using RailwayErp.MvvmDemo.Views;

namespace RailwayErp.MvvmDemo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("inspection/details", typeof(InspectionDetailsPage));
        Routing.RegisterRoute("incident/new", typeof(NewIncidentPage));
    }
}
