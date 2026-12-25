namespace DeviceHub.Models;

public sealed class LocationModel
{
    public LocationModel(
        double latitude,
        double longitude,
        double? accuracyMeters,
        double? altitudeMeters,
        DateTimeOffset timestamp,
        bool reducedAccuracy)
    {
        Latitude = latitude;
        Longitude = longitude;
        AccuracyMeters = accuracyMeters;
        AltitudeMeters = altitudeMeters;
        Timestamp = timestamp;
        ReducedAccuracy = reducedAccuracy;
    }

    public double Latitude { get; }
    public double Longitude { get; }
    public double? AccuracyMeters { get; }
    public double? AltitudeMeters { get; }
    public DateTimeOffset Timestamp { get; }
    public bool ReducedAccuracy { get; }
}
