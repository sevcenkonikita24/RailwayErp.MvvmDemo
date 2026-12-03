using RailwayErp.MvvmDemo.ViewModels;

namespace RailwayErp.MvvmDemo.Views;

public partial class CreateInspectionPage : ContentPage
{
    public CreateInspectionPage(CreateInspectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
