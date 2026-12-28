namespace IoTTelemetryLab.Models;

/// <summary>
/// Незмінна модель одного вимірювання телеметричного датчика.
/// </summary>
public readonly record struct TelemetryReading(
    string DeviceId,
    double Value,
    DateTime Timestamp);