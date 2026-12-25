namespace DeviceHub.Services;

public interface IAppNavigationService
{
    Task NavigateToAsync(string route);
    Task GoBackAsync();
}
