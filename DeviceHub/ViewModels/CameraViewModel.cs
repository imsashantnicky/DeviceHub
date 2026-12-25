using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Services;
using Microsoft.Maui.ApplicationModel;

namespace DeviceHub.ViewModels;

public partial class CameraViewModel : ObservableObject
{
    private readonly ICameraService _cameraService;

    public CameraViewModel(ICameraService cameraService)
    {
        _cameraService = cameraService;
        IsCameraSupported = _cameraService.IsCaptureSupported;
        StatusMessage = IsCameraSupported
            ? "Ready. Tap Capture Photo to open the camera."
            : "Camera capture is not supported on this device.";
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CapturePhotoCommand))]
    private bool isCameraSupported;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CapturePhotoCommand))]
    private bool isBusy;

    [ObservableProperty]
    private bool hasPhoto;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private string photoFileName = "No photo captured yet.";

    [ObservableProperty]
    private ImageSource? photoPreview;

    private bool CanCapturePhoto() => IsCameraSupported && !IsBusy;

    [RelayCommand(CanExecute = nameof(CanCapturePhoto))]
    private async Task CapturePhotoAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Opening camera...";

            var photo = await _cameraService.CapturePhotoAsync();
            if (photo is null)
            {
                StatusMessage = "Capture cancelled. No photo was saved.";
                return;
            }

            PhotoFileName = photo.FileName;
            PhotoPreview = ImageSource.FromFile(photo.FilePath);
            HasPhoto = true;
            StatusMessage = $"Photo captured and saved at {photo.CapturedAt:T}.";
        }
        catch (PermissionException)
        {
            StatusMessage = "Camera permission was denied. Enable camera access in device settings.";
        }
        catch (NotSupportedException ex)
        {
            StatusMessage = ex.Message;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unable to capture photo: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ClearPhoto()
    {
        PhotoPreview = null;
        PhotoFileName = "No photo captured yet.";
        HasPhoto = false;
        StatusMessage = "Preview cleared. The saved file remains in app storage.";
    }

    }
