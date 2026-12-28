using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

public class ConsoleAlertSubscriber
{
    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
            Console.WriteLine($"УВАГА! Critical: {reading.Value:F2}, час: {reading.Timestamp:HH:mm:ss}");
    }
}
