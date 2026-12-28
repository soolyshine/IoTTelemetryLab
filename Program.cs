using System.Text;
using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore;
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
using var context = new AppDbContext();
context.Database.Migrate();
Console.WriteLine("=== CREATE: наповнення бази ===");
while (true)
{
    Console.Write("Назва сенсора (Enter — далі): ");
    var name = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(name)) break;
    if (name.Length > 100 || context.Devices.Any(d => d.Name == name))
    {
        Console.WriteLine("Назва задовга або вже існує.");
        continue;
    }
    DeviceSeeder.SeedDevice(context, name, 50, 0, 35);
    Console.WriteLine($"Додано: {context.Records.Count(r => r.Device.Name == name)} показів.");
}
Console.WriteLine("\n=== READ ===");
foreach (var d in context.Devices.ToList())
    Console.WriteLine($"ID={d.Id}, {d.Name}, показів: {context.Records.Count(r => r.DeviceId == d.Id)}");
Console.WriteLine("\n=== UPDATE: перейменування ===");
Console.Write("ID (Enter — пропустити): ");
if (int.TryParse(Console.ReadLine(), out int id))
{
    var device = context.Devices.FirstOrDefault(d => d.Id == id);
    if (device != null)
    {
        Console.Write("Нова назва: ");
        var name = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(name) && name.Length <= 100 && !context.Devices.Any(d => d.Name == name && d.Id != id))
        {
            device.Name = name;
            context.SaveChanges();
            Console.WriteLine("Оновлено.");
        }
    }
}
Console.WriteLine("\n=== DELETE: видалення показів ===");
Console.Write("Видалити покази нижче швидкості (Enter — пропустити): ");
if (double.TryParse(Console.ReadLine(), out double threshold) && double.IsFinite(threshold))
{
    var records = context.Records.Where(r => r.Value < threshold).ToList();
    Console.WriteLine($"Знайдено: {records.Count}");
    foreach (var r in records.Take(5)) Console.WriteLine($"{r.Id}: {r.Value:F2}, {r.Direction}");
    Console.Write("Видалити? (y/n): ");
    if (Console.ReadLine()?.Trim().ToLowerInvariant() == "y")
    {
        context.Records.RemoveRange(records);
        context.SaveChanges();
        Console.WriteLine("Видалено.");
    }
}
Console.WriteLine("\n=== ВАРІАНТ 8: напрямок вітру ===");
var stats = context.Records.GroupBy(r => r.Direction)
    .Select(g => new { Direction = g.Key, Count = g.Count(), Average = g.Average(r => r.Value) })
    .OrderByDescending(x => x.Average).ToList();
foreach (var s in stats)
    Console.WriteLine($"{s.Direction}: кількість = {s.Count}, середня швидкість = {s.Average:F2} м/с");
