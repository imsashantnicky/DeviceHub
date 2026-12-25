using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Services;

namespace DeviceHub.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly IAppNavigationService _navigationService;

    public HomeViewModel(IAppNavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private string pageTitle = "DeviceHub";

    [ObservableProperty]
    private string description = "Learn device integration using .NET MAUI and MVVM.";

    [RelayCommand]
    private Task OpenBindingDemoAsync()
    {
        return _navigationService.NavigateToAsync("BindingDemoPage");
    }

    [RelayCommand]
    private Task OpenCameraAsync()
    {
        return _navigationService.NavigateToAsync("CameraPage");
    }

    [RelayCommand]
    private Task OpenLocationAsync()
    {
        return _navigationService.NavigateToAsync("LocationPage");
    }

    [RelayCommand]
    private Task OpenFilePickerAsync()
    {
        return _navigationService.NavigateToAsync("FilePickerPage");
    }

    [RelayCommand]
    private Task OpenBarcodeScannerAsync()
    {
        return _navigationService.NavigateToAsync("BarcodeScannerPage");
    }
}
