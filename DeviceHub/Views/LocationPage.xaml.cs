using DeviceHub.ViewModels;

namespace DeviceHub.Views;

public partial class LocationPage : ContentPage
{
    private readonly LocationViewModel _viewModel;

    public LocationPage(LocationViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.StartListeningForUpdates();
    }

    protected override void OnDisappearing()
    {
        if (_viewModel.IsTracking)
        {
            _viewModel.StopTrackingCommand.Execute(null);
        }

        _viewModel.StopListeningForUpdates();
        base.OnDisappearing();
    }
}
