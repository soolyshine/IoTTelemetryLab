using IoTTelemetryLab.Models;
using IoTTelemetryLab.Evaluation;

namespace IoTTelemetryLab.Processing;

public static class TelemetryAnalytics
{
    public static int CountByStatus(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SafetyStatus target,
        SensorEvaluatorRegistry registry)
    {
        return readings.Count(r => registry.Evaluate(type, r.Value) == target);
    }

    public static int CountWarningReadings(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SensorEvaluatorRegistry registry)
    {
        return CountByStatus(readings, type, SafetyStatus.Warning, registry);
    }

    public static IEnumerable<TelemetryReading> TopReadings(
        IEnumerable<TelemetryReading> readings, int count)
    {
        return readings.OrderByDescending(r => r.Value).Take(count);
    }
}
