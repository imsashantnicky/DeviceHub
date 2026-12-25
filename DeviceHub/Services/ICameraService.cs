using DeviceHub.Models;

namespace DeviceHub.Services;

public interface ICameraService
{
    bool IsCaptureSupported { get; }
    Task<PhotoModel?> CapturePhotoAsync();
}
