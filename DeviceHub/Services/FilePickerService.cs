using DeviceHub.Models;
using Microsoft.Maui.Storage;

namespace DeviceHub.Services;

public sealed class FilePickerService : IFilePickerService
{
    private readonly string _importDirectory = Path.Combine(FileSystem.AppDataDirectory, "ImportedFiles");

    public async Task<FilePickerItemModel?> PickSingleAsync(FilePickerCategory category)
    {
        FileResult? result = await FilePicker.Default.PickAsync(CreateOptions(category));
        return result is null ? null : await CopyIntoAppStorageAsync(result);
    }

    public async Task<IReadOnlyList<FilePickerItemModel>> PickMultipleAsync(FilePickerCategory category)
    {
        IEnumerable<FileResult>? results = await FilePicker.Default.PickMultipleAsync(CreateOptions(category));
        var imported = new List<FilePickerItemModel>();
        if (results is null)
        {
            return imported;
        }

        foreach (FileResult result in results)
        {
            imported.Add(await CopyIntoAppStorageAsync(result));
        }

        return imported;
    }

    private static PickOptions CreateOptions(FilePickerCategory category)
    {
        return new PickOptions
        {
            PickerTitle = category switch
            {
                FilePickerCategory.Pdf => "Select a PDF file",
                FilePickerCategory.Images => "Select an image",
                FilePickerCategory.Text => "Select a text file",
                _ => "Select a file"
            },
            FileTypes = CreateFileTypes(category)
        };
    }

    private static FilePickerFileType? CreateFileTypes(FilePickerCategory category)
    {
        return category switch
        {
            FilePickerCategory.Pdf => new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                [DevicePlatform.Android] = ["application/pdf"],
                [DevicePlatform.iOS] = ["com.adobe.pdf"],
                [DevicePlatform.MacCatalyst] = ["com.adobe.pdf"],
                [DevicePlatform.WinUI] = [".pdf"]
            }),
            FilePickerCategory.Images => FilePickerFileType.Images,
            FilePickerCategory.Text => new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                [DevicePlatform.Android] = ["text/plain"],
                [DevicePlatform.iOS] = ["public.plain-text"],
                [DevicePlatform.MacCatalyst] = ["public.plain-text"],
                [DevicePlatform.WinUI] = [".txt", ".csv", ".log"]
            }),
            _ => null
        };
    }

    private async Task<FilePickerItemModel> CopyIntoAppStorageAsync(FileResult result)
    {
        Directory.CreateDirectory(_importDirectory);
        string originalName = Path.GetFileName(result.FileName);
        if (string.IsNullOrWhiteSpace(originalName))
        {
            originalName = "imported-file";
        }

        string extension = Path.GetExtension(originalName);
        string baseName = Path.GetFileNameWithoutExtension(originalName);
        string uniqueName = $"{baseName}_{Guid.NewGuid():N}{extension}";
        string destinationPath = Path.Combine(_importDirectory, uniqueName);

        try
        {
            await using Stream source = await result.OpenReadAsync();
            await using FileStream destination = File.Create(destinationPath);
            await source.CopyToAsync(destination);
        }
        catch
        {
            if (File.Exists(destinationPath))
            {
                File.Delete(destinationPath);
            }

            throw;
        }

        var fileInfo = new FileInfo(destinationPath);
        return new FilePickerItemModel
        {
            FileName = originalName,
            ContentType = string.IsNullOrWhiteSpace(result.ContentType) ? "application/octet-stream" : result.ContentType,
            SavedPath = destinationPath,
            SizeBytes = fileInfo.Length
        };
    }
}
