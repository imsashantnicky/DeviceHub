using DeviceHub.ViewModels;

namespace DeviceHub.Views;

public partial class BindingDemoPage : ContentPage
{
    public BindingDemoPage(BindingDemoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
