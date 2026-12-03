using RailwayErp.MvvmDemo.ViewModels;

namespace RailwayErp.MvvmDemo.Views;

public partial class NewIncidentPage : ContentPage
{
    public NewIncidentPage(NewIncidentViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
