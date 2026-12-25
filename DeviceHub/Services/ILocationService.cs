using DeviceHub.Models;

namespace DeviceHub.Services;

public interface ILocationService
{
    event Action<LocationModel>? LocationChanged;
    Task<LocationModel?> GetCurrentLocationAsync(CancellationToken cancellationToken);
    Task<LocationModel?> GetLastKnownLocationAsync();
    Task<bool> StartForegroundTrackingAsync();
    void StopForegroundTracking();
}
