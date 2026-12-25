using System.Text.Json.Serialization;

namespace DeviceHub.Models;

public sealed class BarcodeScanResultModel
{
    public string Value { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty;
    public DateTime ScannedAt { get; set; }
    public string Source { get; set; } = "Camera";
    public string FileName { get; set; } = string.Empty;

    [JsonIgnore]
    public string ScannedAtDisplay => ScannedAt.ToLocalTime().ToString("g");

    [JsonIgnore]
    public string Preview => Value.Length <= 120 ? Value : Value[..120] + "...";
}
