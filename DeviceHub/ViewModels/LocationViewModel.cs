using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Models;
using DeviceHub.Services;
using Microsoft.Maui.ApplicationModel;

namespace DeviceHub.ViewModels;

public partial class LocationViewModel : ObservableObject
{
    private readonly ILocationService _locationService;
    private CancellationTokenSource? _locationCts;

    public LocationViewModel(ILocationService locationService)
    {
        _locationService = locationService;
        StatusMessage = "Choose an action to retrieve your location.";
    }

    public void StartListeningForUpdates()
    {
        _locationService.LocationChanged -= OnLocationChanged;
        _locationService.LocationChanged += OnLocationChanged;
    }

    public void StopListeningForUpdates()
    {
        _locationService.LocationChanged -= OnLocationChanged;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLocation))]
    [NotifyPropertyChangedFor(nameof(LatitudeText))]
    [NotifyPropertyChangedFor(nameof(LongitudeText))]
    [NotifyPropertyChangedFor(nameof(AccuracyText))]
    [NotifyPropertyChangedFor(nameof(AltitudeText))]
    [NotifyPropertyChangedFor(nameof(TimestampText))]
    [NotifyPropertyChangedFor(nameof(PrecisionText))]
    private LocationModel? currentLocation;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GetCurrentLocationCommand))]
    [NotifyCanExecuteChangedFor(nameof(GetLastKnownLocationCommand))]
    [NotifyCanExecuteChangedFor(nameof(StartTrackingCommand))]
    private bool isBusy;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GetCurrentLocationCommand))]
    [NotifyCanExecuteChangedFor(nameof(GetLastKnownLocationCommand))]
    [NotifyCanExecuteChangedFor(nameof(StartTrackingCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopTrackingCommand))]
    private bool isTracking;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public bool HasLocation => CurrentLocation is not null;
    public string LatitudeText => CurrentLocation is null ? "Latitude: —" : $"Latitude: {CurrentLocation.Latitude:F6}";
    public string LongitudeText => CurrentLocation is null ? "Longitude: —" : $"Longitude: {CurrentLocation.Longitude:F6}";
    public string AccuracyText => CurrentLocation?.AccuracyMeters is double accuracy ? $"Accuracy: approximately {accuracy:F1} m" : "Accuracy: not provided";
    public string AltitudeText => CurrentLocation?.AltitudeMeters is double altitude ? $"Altitude: {altitude:F1} m" : "Altitude: not provided";
    public string TimestampText => CurrentLocation is null ? "Timestamp: —" : $"Timestamp: {CurrentLocation.Timestamp.LocalDateTime:G}";
    public string PrecisionText => CurrentLocation?.ReducedAccuracy == true ? "Precision: reduced / approximate" : "Precision: standard (platform-reported)";

    private bool CanGetLocation() => !IsBusy && !IsTracking;
    private bool CanStartTracking() => !IsBusy && !IsTracking;
    private bool CanStopTracking() => IsTracking;

    [RelayCommand(CanExecute = nameof(CanGetLocation))]
    private async Task GetCurrentLocationAsync()
    {
        _locationCts = new CancellationTokenSource();
        try
        {
            IsBusy = true;
            StatusMessage = "Requesting current location...";
            LocationModel? result = await _locationService.GetCurrentLocationAsync(_locationCts.Token);
            if (result is null)
            {
                StatusMessage = "The device could not determine a current location.";
                return;
            }

            CurrentLocation = result;
            StatusMessage = "Current location retrieved successfully.";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Location request cancelled.";
        }
        catch (PermissionException)
        {
            StatusMessage = "Location permission was denied. Enable location access in device settings.";
        }
        catch (FeatureNotEnabledException)
        {
            StatusMessage = "Location services are turned off on this device.";
        }
        catch (FeatureNotSupportedException)
        {
            StatusMessage = "Location is not supported on this device.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to get location: {ex.Message}";
        }
        finally
        {
            _locationCts?.Dispose();
            _locationCts = null;
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanGetLocation))]
    private async Task GetLastKnownLocationAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Checking cached location...";
            LocationModel? result = await _locationService.GetLastKnownLocationAsync();
            if (result is null)
            {
                StatusMessage = "No last known location is available.";
                return;
            }

            CurrentLocation = result;
            StatusMessage = "Last known location loaded. It may be older than the current position.";
        }
        catch (PermissionException)
        {
            StatusMessage = "Location permission is required to read the cached location.";
        }
        catch (FeatureNotEnabledException)
        {
            StatusMessage = "Location services are turned off.";
        }
        catch (FeatureNotSupportedException)
        {
            StatusMessage = "Location is not supported on this device.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to read cached location: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void CancelLocationRequest()
    {
        if (_locationCts is { IsCancellationRequested: false })
        {
            _locationCts.Cancel();
            StatusMessage = "Cancelling location request...";
        }
    }

    [RelayCommand(CanExecute = nameof(CanStartTracking))]
    private async Task StartTrackingAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Starting foreground location updates...";
            bool started = await _locationService.StartForegroundTrackingAsync();
            if (!started)
            {
                StatusMessage = "The platform could not start location updates.";
                return;
            }

            IsTracking = true;
            StatusMessage = "Foreground tracking is active. Updates appear as the device moves.";
        }
        catch (PermissionException)
        {
            StatusMessage = "Location permission is required for foreground tracking.";
        }
        catch (FeatureNotEnabledException)
        {
            StatusMessage = "Turn on device location services and try again.";
        }
        catch (FeatureNotSupportedException)
        {
            StatusMessage = "Foreground location tracking is not supported.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to start tracking: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanStopTracking))]
    private Task StopTrackingAsync()
    {
        _locationService.StopForegroundTracking();
        IsTracking = false;
        StatusMessage = "Foreground location tracking stopped.";
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void ClearLocation()
    {
        CurrentLocation = null;
        StatusMessage = "Displayed location details cleared.";
    }

    private void OnLocationChanged(LocationModel location)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            CurrentLocation = location;
            StatusMessage = "Foreground location update received.";
        });
    }
}
