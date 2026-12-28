using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
namespace IoTTelemetryLab.Data;
public static class DeviceSeeder
{
    private static readonly string[] Directions = { "N", "E", "S", "W" };
    public static void SeedDevice(AppDbContext context, string name, int count, double min, double max)
    {
        var device = new Device { Name = name };
        var readings = TelemetryCleaner.RemoveInvalid(TelemetryGenerator.GenerateRawBatch(name, count, min, max));
        foreach (var reading in readings)
            device.Records.Add(new TelemetryRecord {
                Value = reading.Value, Timestamp = reading.Timestamp,
                Direction = Directions[Random.Shared.Next(Directions.Length)]
            });
        context.Devices.Add(device);
        context.SaveChanges();
    }
}
