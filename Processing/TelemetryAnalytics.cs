using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Виконує аналітичну обробку очищених телеметричних даних.
/// </summary>
public static class TelemetryAnalytics
{
    /// <summary>
    /// Підраховує кількість вимірювань із заданим статусом.
    /// </summary>
    public static int CountByStatus(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SafetyStatus target)
    {
        return readings.Count(r =>
            StatusEvaluator.Evaluate(type, r.Value) == target);
    }

    /// <summary>
    /// Підраховує кількість показів у діапазоні Warning.
    /// Використовує LINQ Count для фільтрації за статусом.
    /// </summary>
    public static int CountWarningReadings(
        IEnumerable<TelemetryReading> readings,
        SensorType type)
    {
        return readings.Count(r =>
            StatusEvaluator.Evaluate(type, r.Value)
            == SafetyStatus.Warning);
    }

    /// <summary>
    /// Повертає п'ять найбільших показів швидкості вітру.
    /// </summary>
    public static IEnumerable<TelemetryReading> TopReadings(
        IEnumerable<TelemetryReading> readings,
        int count)
    {
        return readings
            .OrderByDescending(r => r.Value)
            .Take(count);
    }
}