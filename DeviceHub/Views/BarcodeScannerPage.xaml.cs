using DeviceHub.Models;
using DeviceHub.ViewModels;
#if ANDROID || IOS || MACCATALYST
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
#endif

namespace DeviceHub.Views;

public partial class BarcodeScannerPage : ContentPage
{
    private readonly BarcodeScannerViewModel _viewModel;
#if ANDROID || IOS || MACCATALYST
    private CameraBarcodeReaderView? _cameraView;
    private bool _scannerEventsAttached;
#endif

    public BarcodeScannerPage(BarcodeScannerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
#if ANDROID || IOS || MACCATALYST
        _cameraView = new CameraBarcodeReaderView
        {
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill,
            IsDetecting = false,
            Options = new BarcodeReaderOptions
            {
                Formats = BarcodeFormats.All,
                AutoRotate = true,
                Multiple = false,
                TryHarder = true,
                DelayBetweenAnalyzingFrames = 150,
                InitialDelayBeforeAnalyzingFrames = 300,
                DelayBetweenContinuousScans = 1000
            }
        };
        ScannerHost.Children.Add(_cameraView);
        AttachScannerEvents();
#else
        _viewModel.ReportUnsupported();
        ScannerHost.Children.Add(new Label
        {
            Text = "Live barcode scanning is not supported on Windows. Image scanning remains available.",
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        });
#endif
    }

#if ANDROID || IOS || MACCATALYST
    private void AttachScannerEvents()
    {
        if (_scannerEventsAttached || _cameraView is null)
        {
            return;
        }

        _cameraView.BarcodesDetected += OnBarcodesDetected;
        _viewModel.FlipCameraRequested += OnFlipCameraRequested;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _scannerEventsAttached = true;
    }

    private void DetachScannerEvents()
    {
        if (!_scannerEventsAttached || _cameraView is null)
        {
            return;
        }

        _cameraView.BarcodesDetected -= OnBarcodesDetected;
        _viewModel.FlipCameraRequested -= OnFlipCameraRequested;
        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        _scannerEventsAttached = false;
    }

    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        List<BarcodeScanResultModel> mappedResults = e.Results
            .Where(result => !string.IsNullOrWhiteSpace(result.Value))
            .Select(result => new BarcodeScanResultModel
            {
                Value = result.Value,
                Format = result.Format.ToString(),
                ScannedAt = DateTime.Now,
                Source = "Camera"
            })
            .ToList();

        MainThread.BeginInvokeOnMainThread(async () => await _viewModel.AddDetectedResultsAsync(mappedResults));
    }

    private void OnFlipCameraRequested(object? sender, EventArgs e)
    {
        if (_cameraView is not null)
        {
            _cameraView.CameraLocation = _cameraView.CameraLocation == CameraLocation.Rear
                ? CameraLocation.Front
                : CameraLocation.Rear;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (_cameraView is null)
        {
            return;
        }

        if (e.PropertyName == nameof(BarcodeScannerViewModel.IsScanning))
        {
            _cameraView.IsDetecting = _viewModel.IsScanning;
        }
        else if (e.PropertyName == nameof(BarcodeScannerViewModel.IsTorchOn))
        {
            _cameraView.IsTorchOn = _viewModel.IsTorchOn;
        }
    }
#endif

    protected override async void OnAppearing()
    {
        base.OnAppearing();
#if ANDROID || IOS || MACCATALYST
        AttachScannerEvents();
#endif
        await _viewModel.LoadHistoryAsync();
    }

    protected override void OnDisappearing()
    {
        _viewModel.StopScanningCommand.Execute(null);
#if ANDROID || IOS || MACCATALYST
        DetachScannerEvents();
#endif
        base.OnDisappearing();
    }
}
