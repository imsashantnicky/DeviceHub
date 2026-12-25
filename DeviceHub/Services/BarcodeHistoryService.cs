using System.Text.Json;
using DeviceHub.Models;
using Microsoft.Maui.Storage;

namespace DeviceHub.Services;

public sealed class BarcodeHistoryService : IBarcodeHistoryService
{
    private readonly string _path = Path.Combine(FileSystem.AppDataDirectory, "barcode-history.json");
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public async Task<List<BarcodeScanResultModel>> LoadAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (!File.Exists(_path))
            {
                return [];
            }

            await using var stream = File.OpenRead(_path);
            return await JsonSerializer.DeserializeAsync<List<BarcodeScanResultModel>>(stream, _options) ?? [];
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAsync(IEnumerable<BarcodeScanResultModel> results)
    {
        await _gate.WaitAsync();
        string temporaryPath = _path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            await using (var stream = File.Create(temporaryPath))
            {
                await JsonSerializer.SerializeAsync(stream, results.ToList(), _options);
            }

            File.Move(temporaryPath, _path, overwrite: true);
        }
        finally
        {
            try
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
            finally
            {
                _gate.Release();
            }
        }
    }
}
