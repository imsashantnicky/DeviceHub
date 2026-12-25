using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Models;
using DeviceHub.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using SkiaSharp;
using ZXing.Net.Maui;
#if WINDOWS
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using ZXing.Net.Maui.Readers;
#endif

namespace DeviceHub.ViewModels;

public partial class BarcodeScannerViewModel : ObservableObject
{
    private readonly IBarcodeHistoryService _historyService;
    private readonly HashSet<string> _seenKeys = new(StringComparer.Ordinal);
    private bool _historyLoaded;
    private string? _selectedPreviewPath;

    public BarcodeScannerViewModel(IBarcodeHistoryService historyService)
    {
        _historyService = historyService;
    }

    public ObservableCollection<BarcodeScanResultModel> Results { get; } = [];

    [ObservableProperty]
    private bool isScanning;

    [ObservableProperty]
    private bool isTorchOn;

    [ObservableProperty]
    private bool hasCameraPermission;

    [ObservableProperty]
    private bool isScannerSupported = true;

    [ObservableProperty]
    private bool isProcessingImage;

    [ObservableProperty]
    private bool hasSelectedImage;

    [ObservableProperty]
    private string statusMessage = "Tap Start Scanner or select a barcode image.";

    [ObservableProperty]
    private string latestValue = "No code scanned yet.";

    [ObservableProperty]
    private string selectedImageName = "No image selected.";

    [ObservableProperty]
    private ImageSource? selectedImagePreview;

    public event EventHandler? FlipCameraRequested;

    public async Task LoadHistoryAsync()
    {
        if (_historyLoaded)
        {
            return;
        }

        try
        {
            List<BarcodeScanResultModel> history = await _historyService.LoadAsync();
            Results.Clear();
            _seenKeys.Clear();
            foreach (BarcodeScanResultModel result in history)
            {
                Results.Add(result);
                _seenKeys.Add($"{result.Format}|{result.Value}");
            }

            if (Results.Count > 0)
            {
                LatestValue = Results[0].Value;
            }

            StatusMessage = $"Loaded {Results.Count} saved scan results.";
            _historyLoaded = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not load scan history: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task StartScanningAsync()
    {
        if (!IsScannerSupported)
        {
            IsScanning = false;
            StatusMessage = "Live barcode scanning is not supported on this platform.";
            return;
        }

        try
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            HasCameraPermission = status == PermissionStatus.Granted;
            if (!HasCameraPermission)
            {
                IsScanning = false;
                StatusMessage = "Camera permission was not granted.";
                return;
            }

            IsScanning = true;
            StatusMessage = "Scanner is active. Point the camera at a code.";
        }
        catch (Exception ex)
        {
            IsScanning = false;
            StatusMessage = $"Could not start scanner: {ex.Message}";
        }
    }

    [RelayCommand]
    private void StopScanning()
    {
        IsScanning = false;
        IsTorchOn = false;
        StatusMessage = "Scanner stopped.";
    }

    [RelayCommand]
    private void ToggleTorch()
    {
        IsTorchOn = !IsTorchOn;
    }

    [RelayCommand]
    private void FlipCamera()
    {
        FlipCameraRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private async Task PickAndScanImageAsync()
    {
        try
        {
            StopScanning();
            IsProcessingImage = true;
            FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a barcode or QR code image",
                FileTypes = FilePickerFileType.Images
            });

            if (file is null)
            {
                StatusMessage = "Image selection cancelled.";
                return;
            }

            SelectedImageName = file.FileName;
            await using Stream input = await file.OpenReadAsync();
            using SKBitmap? bitmap = SKBitmap.Decode(input);
            if (bitmap is null)
            {
                StatusMessage = "Unable to read this image format. Try a PNG or JPEG image.";
                return;
            }

            var normalizedInfo = new SKImageInfo(bitmap.Width, bitmap.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var normalizedBitmap = new SKBitmap(normalizedInfo);
            using (var canvas = new SKCanvas(normalizedBitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(bitmap, 0, 0);
            }

            using SKImage skImage = SKImage.FromBitmap(normalizedBitmap);
            using SKData? pngData = skImage.Encode(SKEncodedImageFormat.Png, 100);
            if (pngData is null)
            {
                StatusMessage = "Could not convert image to PNG.";
                return;
            }

            string savedPath = Path.Combine(FileSystem.AppDataDirectory, $"barcode_image_{Guid.NewGuid():N}.png");
            await File.WriteAllBytesAsync(savedPath, pngData.ToArray());
            RemovePreviousPreview();
            _selectedPreviewPath = savedPath;
            SelectedImagePreview = ImageSource.FromFile(savedPath);
            HasSelectedImage = true;

            var options = new BarcodeReaderOptions
            {
                Formats = BarcodeFormats.All,
                AutoRotate = true,
                Multiple = true,
                TryHarder = true
            };
#if WINDOWS
            const int bytesPerPixel = 4;
            int destinationStride = checked(normalizedBitmap.Width * bytesPerPixel);
            byte[] pixelBytes = new byte[checked(destinationStride * normalizedBitmap.Height)];
            for (int row = 0; row < normalizedBitmap.Height; row++)
            {
                Marshal.Copy(
                    IntPtr.Add(normalizedBitmap.GetPixels(), row * normalizedBitmap.RowBytes),
                    pixelBytes,
                    row * destinationStride,
                    destinationStride);
            }

            using var softwareBitmap = SoftwareBitmap.CreateCopyFromBuffer(
                pixelBytes.AsBuffer(),
                BitmapPixelFormat.Bgra8,
                normalizedBitmap.Width,
                normalizedBitmap.Height,
                BitmapAlphaMode.Premultiplied);
            var barcodeReader = new ZXingBarcodeReader { Options = options };
            var decoded = barcodeReader.Decode(new PixelBufferHolder
            {
                Data = softwareBitmap,
                Size = new Microsoft.Maui.Graphics.Size(normalizedBitmap.Width, normalizedBitmap.Height)
            });
#else
            using Stream normalizedStream = pngData.AsStream();
            var decoded = await BarcodeReader.DecodeAsync(normalizedStream, options);
#endif
            if (decoded is null || decoded.Length == 0)
            {
                StatusMessage = "No barcode or QR code was detected in this image.";
                return;
            }

            int added = 0;
            foreach (var item in decoded)
            {
                if (string.IsNullOrWhiteSpace(item.Value))
                {
                    continue;
                }

                var result = new BarcodeScanResultModel
                {
                    Value = item.Value,
                    Format = item.Format.ToString(),
                    ScannedAt = DateTime.Now,
                    Source = "Image",
                    FileName = file.FileName
                };
                if (!_seenKeys.Add($"{result.Format}|{result.Value}"))
                {
                    continue;
                }

                Results.Insert(0, result);
                LatestValue = result.Value;
                added++;
            }

            if (added > 0)
            {
                StatusMessage = $"Decoded and saved {added} new result(s).";
                await SaveHistoryAsync();
            }
            else
            {
                StatusMessage = "No new results. These codes may already exist in history.";
            }
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Image selection cancelled.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Image scanning failed: {ex.Message}";
        }
        finally
        {
            IsProcessingImage = false;
        }
    }

    [RelayCommand]
    private void ClearSelectedImage()
    {
        RemovePreviousPreview();
        _selectedPreviewPath = null;
        SelectedImagePreview = null;
        SelectedImageName = "No image selected.";
        HasSelectedImage = false;
    }

    [RelayCommand]
    private async Task ClearResultsAsync()
    {
        Results.Clear();
        _seenKeys.Clear();
        LatestValue = "No code scanned yet.";
        await SaveHistoryAsync();
        StatusMessage = IsScanning ? "History cleared. Scanner is still active." : "Saved scan history cleared.";
    }

    public async Task AddDetectedResultsAsync(IEnumerable<BarcodeScanResultModel> detectedResults)
    {
        if (!IsScanning)
        {
            return;
        }

        bool changed = false;
        foreach (BarcodeScanResultModel result in detectedResults)
        {
            if (string.IsNullOrWhiteSpace(result.Value))
            {
                continue;
            }

            result.Source = "Camera";
            string key = $"{result.Format}|{result.Value}";
            if (!_seenKeys.Add(key))
            {
                continue;
            }

            Results.Insert(0, result);
            LatestValue = result.Value;
            changed = true;
        }

        if (changed)
        {
            StatusMessage = "Camera scan result saved.";
            await SaveHistoryAsync();
        }
    }

    public void ReportUnsupported()
    {
        IsScannerSupported = false;
        IsScanning = false;
        HasCameraPermission = false;
        StatusMessage = "Live barcode scanning is not supported on this platform.";
    }

    private async Task SaveHistoryAsync()
    {
        try
        {
            await _historyService.SaveAsync(Results);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Scan completed, but saving history failed: {ex.Message}";
        }
    }

    private void RemovePreviousPreview()
    {
        if (_selectedPreviewPath is not null && File.Exists(_selectedPreviewPath))
        {
            File.Delete(_selectedPreviewPath);
        }
    }
}
