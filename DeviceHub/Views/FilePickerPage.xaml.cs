using DeviceHub.ViewModels;

namespace DeviceHub.Views;

public partial class FilePickerPage : ContentPage
{
    public FilePickerPage(FilePickerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
