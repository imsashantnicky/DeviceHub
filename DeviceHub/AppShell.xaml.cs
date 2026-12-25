using DeviceHub.Views;

namespace DeviceHub;

public partial class AppShell : Shell
{
    public AppShell(HomePage homePage)
    {
        InitializeComponent();

        var homeContent = new ShellContent
        {
            Title = "Home",
            Route = "home",
            Content = homePage
        };
        var homeSection = new ShellSection { Title = "Home" };
        homeSection.Items.Add(homeContent);

        var homeFlyout = new FlyoutItem
        {
            Title = "DeviceHub",
            Route = "devicehub"
        };
        homeFlyout.Items.Add(homeSection);
        Items.Add(homeFlyout);

        Routing.RegisterRoute(nameof(BindingDemoPage), typeof(BindingDemoPage));
        Routing.RegisterRoute(nameof(CameraPage), typeof(CameraPage));
        Routing.RegisterRoute(nameof(LocationPage), typeof(LocationPage));
        Routing.RegisterRoute(nameof(FilePickerPage), typeof(FilePickerPage));
        Routing.RegisterRoute(nameof(BarcodeScannerPage), typeof(BarcodeScannerPage));
    }
}
