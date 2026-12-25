namespace DeviceHub.Models;

public sealed class FilePickerItemModel
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public string SavedPath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }

    public string SizeDisplay => SizeBytes < 1024
        ? $"{SizeBytes} B"
        : SizeBytes < 1024 * 1024
            ? $"{SizeBytes / 1024d:0.##} KB"
            : $"{SizeBytes / (1024d * 1024d):0.##} MB";

    public string TypeDisplay => string.IsNullOrWhiteSpace(ContentType)
        ? "Unknown file type"
        : ContentType;
}
