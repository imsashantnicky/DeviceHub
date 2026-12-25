using DeviceHub.Models;
using Microsoft.Maui.Devices.Sensors;

namespace DeviceHub.Services;

public sealed class LocationService : ILocationService
{
    public event Action<LocationModel>? LocationChanged;

    public async Task<LocationModel?> GetCurrentLocationAsync(CancellationToken cancellationToken)
    {
        var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
        Location? location = await Geolocation.Default.GetLocationAsync(request, cancellationToken);
        return location is null ? null : Map(location);
    }

    public async Task<LocationModel?> GetLastKnownLocationAsync()
    {
        Location? location = await Geolocation.Default.GetLastKnownLocationAsync();
        return location is null ? null : Map(location);
    }

    public async Task<bool> StartForegroundTrackingAsync()
    {
        if (Geolocation.Default.IsListeningForeground)
        {
            return true;
        }

        Geolocation.Default.LocationChanged -= OnPlatformLocationChanged;
        Geolocation.Default.LocationChanged += OnPlatformLocationChanged;
        try
        {
            var request = new GeolocationListeningRequest(GeolocationAccuracy.Medium);
            bool started = await Geolocation.Default.StartListeningForegroundAsync(request);
            if (!started)
            {
                Geolocation.Default.LocationChanged -= OnPlatformLocationChanged;
            }

            return started;
        }
        catch
        {
            Geolocation.Default.LocationChanged -= OnPlatformLocationChanged;
            throw;
        }
    }

    public void StopForegroundTracking()
    {
        Geolocation.Default.LocationChanged -= OnPlatformLocationChanged;
        Geolocation.Default.StopListeningForeground();
    }

    private void OnPlatformLocationChanged(object? sender, GeolocationLocationChangedEventArgs e)
    {
        LocationChanged?.Invoke(Map(e.Location));
    }

    private static LocationModel Map(Location location)
    {
        return new LocationModel(
            location.Latitude,
            location.Longitude,
            location.Accuracy,
            location.Altitude,
            location.Timestamp,
            location.ReducedAccuracy);
    }
}
