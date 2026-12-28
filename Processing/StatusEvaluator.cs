using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Визначає рівень небезпеки телеметричних показів.
/// </summary>
public static class StatusEvaluator
{
    /// <summary>
    /// Визначає статус вимірювання відповідно до типу датчика.
    /// </summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="value">Значення вимірювання.</param>
    /// <returns>Статус безпеки вимірювання.</returns>
    public static SafetyStatus Evaluate(SensorType type, double value) =>
        type switch
        {
            SensorType.WindSpeed => value switch
            {
                // Понад 25 м/с — критична швидкість вітру.
                > 25 => SafetyStatus.Critical,

                // Понад 15 і до 25 м/с включно — попередження.
                > 15 and <= 25 => SafetyStatus.Warning,

                // Решта значень — нормальний стан.
                _ => SafetyStatus.Normal
            },

            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
}