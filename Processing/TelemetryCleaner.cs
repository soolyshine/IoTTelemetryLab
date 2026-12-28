using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Виконує очищення телеметричних даних від некоректних вимірювань.
/// </summary>
public static class TelemetryCleaner
{
    private const double ErrorMarker = -999.0;

    /// <summary>
    /// Видаляє покази з NaN та спеціальним маркером апаратної помилки.
    /// </summary>
    /// <param name="raw">Початковий набір вимірювань.</param>
    /// <returns>Послідовність коректних вимірювань.</returns>
    public static IEnumerable<TelemetryReading> RemoveInvalid(
        IEnumerable<TelemetryReading> raw)
    {
        return raw.Where(r =>
            !double.IsNaN(r.Value) &&
            r.Value != ErrorMarker);
    }
}