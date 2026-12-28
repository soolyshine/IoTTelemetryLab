namespace IoTTelemetryLab.Models;
public class TelemetryRecord
{
    public int Id { get; set; }
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public string Direction { get; set; } = string.Empty;
}
