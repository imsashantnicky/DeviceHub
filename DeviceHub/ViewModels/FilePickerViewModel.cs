using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeviceHub.Models;
using DeviceHub.Services;

namespace DeviceHub.ViewModels;

public partial class FilePickerViewModel : ObservableObject
{
    private readonly IFilePickerService _filePickerService;

    public FilePickerViewModel(IFilePickerService filePickerService)
    {
        _filePickerService = filePickerService;
    }

    public ObservableCollection<FilePickerItemModel> Files { get; } = [];

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Choose a file or select multiple files.";

    [RelayCommand]
    private Task PickSingleAsync() => PickSingleForCategoryAsync(FilePickerCategory.All);

    [RelayCommand]
    private Task PickPdfAsync() => PickSingleForCategoryAsync(FilePickerCategory.Pdf);

    [RelayCommand]
    private Task PickImageAsync() => PickSingleForCategoryAsync(FilePickerCategory.Images);

    [RelayCommand]
    private Task PickTextAsync() => PickSingleForCategoryAsync(FilePickerCategory.Text);

    [RelayCommand]
    private Task PickMultipleAsync() => PickMultipleForCategoryAsync(FilePickerCategory.All);

    [RelayCommand]
    private Task PickMultiplePdfsAsync() => PickMultipleForCategoryAsync(FilePickerCategory.Pdf);

    [RelayCommand]
    private void ClearList()
    {
        Files.Clear();
        StatusMessage = "The page list is cleared. Imported files remain in app storage.";
    }

    private async Task PickSingleForCategoryAsync(FilePickerCategory category)
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Opening file picker...";
            FilePickerItemModel? item = await _filePickerService.PickSingleAsync(category);
            if (item is null)
            {
                StatusMessage = "Selection cancelled.";
                return;
            }

            Files.Insert(0, item);
            StatusMessage = $"Imported {item.FileName} ({item.SizeDisplay}).";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "The file picker operation was cancelled.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not import file: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task PickMultipleForCategoryAsync(FilePickerCategory category)
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Opening multi-file picker...";
            IReadOnlyList<FilePickerItemModel> items = await _filePickerService.PickMultipleAsync(category);
            if (items.Count == 0)
            {
                StatusMessage = "No files were selected.";
                return;
            }

            foreach (FilePickerItemModel item in items)
            {
                Files.Insert(0, item);
            }

            StatusMessage = $"Imported {items.Count} file(s).";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "The file picker operation was cancelled.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not import files: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
