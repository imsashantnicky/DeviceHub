using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DeviceHub.ViewModels;

public partial class BindingDemoViewModel : ObservableObject
{
    public BindingDemoViewModel()
    {
        StatusMessage = "Enter your name to begin.";
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Greeting))]
    private string name = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CounterText))]
    private int counter;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public string Greeting => string.IsNullOrWhiteSpace(Name)
        ? "Hello! Enter your name."
        : $"Hello, {Name}! Welcome to DeviceHub.";

    public string CounterText => $"Counter Value: {Counter}";

    [RelayCommand]
    private void IncrementCounter()
    {
        Counter++;
        StatusMessage = "Counter increased successfully.";
    }

    [RelayCommand]
    private void ResetCounter()
    {
        Counter = 0;
        Name = string.Empty;
        StatusMessage = "All values have been reset.";
    }
}
