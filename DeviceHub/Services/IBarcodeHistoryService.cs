using DeviceHub.Models;

namespace DeviceHub.Services;

public interface IBarcodeHistoryService
{
    Task<List<BarcodeScanResultModel>> LoadAsync();
    Task SaveAsync(IEnumerable<BarcodeScanResultModel> results);
}
