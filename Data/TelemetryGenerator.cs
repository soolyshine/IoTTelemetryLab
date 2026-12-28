using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Генерує тестові телеметричні дані з можливими апаратними помилками.
/// </summary>
public static class TelemetryGenerator
{
    /// <summary>
    /// Створює набір випадкових вимірювань датчика.
    /// </summary>
    /// <param name="deviceId">Ідентифікатор датчика.</param>
    /// <param name="count">Кількість вимірювань.</param>
    /// <param name="minValue">Мінімальне коректне значення.</param>
    /// <param name="maxValue">Максимальне коректне значення.</param>
    /// <returns>Список згенерованих вимірювань.</returns>
    public static List<TelemetryReading> GenerateRawBatch(
        string deviceId,
        int count,
        double minValue,
        double maxValue)
    {
        var random = new Random();
        var readings = new List<TelemetryReading>();
        var baseTime = DateTime.UtcNow;

        for (int i = 0; i < count; i++)
        {
            double value = random.NextDouble() < 0.1
                ? (random.Next(2) == 0 ? -999.0 : double.NaN)
                : Math.Round(
                    minValue + random.NextDouble() * (maxValue - minValue),
                    2);

            readings.Add(new TelemetryReading(
                deviceId,
                value,
                baseTime.AddSeconds(i * 5)));
        }

        return readings;
    }
}