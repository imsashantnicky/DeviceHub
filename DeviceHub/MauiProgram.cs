using DeviceHub.Services;
using DeviceHub.ViewModels;
using DeviceHub.Views;
using Microsoft.Extensions.Logging;
#if ANDROID || IOS || MACCATALYST
using ZXing.Net.Maui.Controls;
#endif

namespace DeviceHub;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
#if ANDROID || IOS || MACCATALYST
            .UseBarcodeReader()
#endif
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<BindingDemoPage>();
        builder.Services.AddTransient<CameraPage>();
        builder.Services.AddTransient<LocationPage>();
        builder.Services.AddTransient<FilePickerPage>();
        builder.Services.AddTransient<BarcodeScannerPage>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<BindingDemoViewModel>();
        builder.Services.AddTransient<CameraViewModel>();
        builder.Services.AddTransient<LocationViewModel>();
        builder.Services.AddTransient<FilePickerViewModel>();
        builder.Services.AddTransient<BarcodeScannerViewModel>();
        builder.Services.AddSingleton<IAppNavigationService, AppNavigationService>();
        builder.Services.AddSingleton<ICameraService, CameraService>();
        builder.Services.AddSingleton<ILocationService, LocationService>();
        builder.Services.AddSingleton<IFilePickerService, FilePickerService>();
        builder.Services.AddSingleton<IBarcodeHistoryService, BarcodeHistoryService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
