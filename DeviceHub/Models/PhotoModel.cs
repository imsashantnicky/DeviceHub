namespace DeviceHub.Models;

public sealed class PhotoModel
{
    public PhotoModel(string fileName, string filePath, DateTime capturedAt)
    {
        FileName = fileName;
        FilePath = filePath;
        CapturedAt = capturedAt;
    }

    public string FileName { get; }
    public string FilePath { get; }
    public DateTime CapturedAt { get; }
}
