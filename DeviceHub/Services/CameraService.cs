using DeviceHub.Models;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace DeviceHub.Services;

public sealed class CameraService : ICameraService
{
    public bool IsCaptureSupported => MediaPicker.Default.IsCaptureSupported;

    public async Task<PhotoModel?> CapturePhotoAsync()
    {
        if (!IsCaptureSupported)
        {
            throw new NotSupportedException("Camera capture is not supported on this device.");
        }

        FileResult? capturedFile = await MediaPicker.Default.CapturePhotoAsync(
            new MediaPickerOptions
            {
                Title = "Capture a DeviceHub photo"
            });

        if (capturedFile is null)
        {
            return null;
        }

        string extension = Path.GetExtension(capturedFile.FileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = ".jpg";
        }

        DateTime capturedAt = DateTime.Now;
        string fileName = $"devicehub_{capturedAt:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{extension}";
        string destinationPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        await using Stream sourceStream = await capturedFile.OpenReadAsync();
        await using FileStream destinationStream = File.Create(destinationPath);
        await sourceStream.CopyToAsync(destinationStream);

        return new PhotoModel(fileName, destinationPath, capturedAt);
    }
}
