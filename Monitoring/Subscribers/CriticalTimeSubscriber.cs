using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

public class CriticalTimeSubscriber
{
    private DateTime? _previousCriticalTime;

    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status != SafetyStatus.Critical)
            return;

        if (_previousCriticalTime.HasValue)
        {
            TimeSpan difference = reading.Timestamp - _previousCriticalTime.Value;
            Console.WriteLine($"Час між послідовними Critical: {difference}");
        }

        _previousCriticalTime = reading.Timestamp;
    }
}
