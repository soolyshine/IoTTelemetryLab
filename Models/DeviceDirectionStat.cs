namespace IoTTelemetryLab.Models;

public record DeviceDirectionStat(
    int DeviceId,
    string DeviceName,
    int RecordsCount,
    double? AverageSpeed);
