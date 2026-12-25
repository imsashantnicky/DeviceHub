using DeviceHub.Models;

namespace DeviceHub.Services;

public enum FilePickerCategory
{
    All,
    Pdf,
    Images,
    Text
}

public interface IFilePickerService
{
    Task<FilePickerItemModel?> PickSingleAsync(FilePickerCategory category);
    Task<IReadOnlyList<FilePickerItemModel>> PickMultipleAsync(FilePickerCategory category);
}
