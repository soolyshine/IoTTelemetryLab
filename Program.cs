using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// 1. Реєстрація служб та конфігурації.
var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Не знайдено ConnectionStrings:Default у appsettings.json.");

var connectionBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(connectionBuilder.DataSource))
    connectionBuilder.DataSource = Path.Combine(
        AppContext.BaseDirectory, connectionBuilder.DataSource);

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(connectionBuilder.ConnectionString)
    .LogTo(
        SqlCommandCounter.OnLog,
        new[] { DbLoggerCategory.Database.Command.Name },
        LogLevel.Information));

builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(
    builder.Configuration.GetSection("Telemetry"));

// 2. Побудова контейнера.
using var host = builder.Build();

// 3. Робота зі Scoped-службами у межах scope.
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

var context = services.GetRequiredService<AppDbContext>();
await context.Database.MigrateAsync();

var repository = services.GetRequiredService<ITelemetryRepository>();
var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;

// Заповнюємо БД лише під час першого запуску.
if ((await repository.GetAllDevicesAsync()).Count == 0)
{
    foreach (var name in new[] { "sensor-07", "sensor-12", "sensor-19" })
    {
        var saved = await DeviceSeeder.SeedAsync(
            repository,
            name,
            settings.ReadingCount,
            settings.MinValue,
            settings.MaxValue);

        Console.WriteLine(
            $"Створено '{name}'. Згенеровано: {settings.ReadingCount}, збережено: {saved}");
    }
}

// Демонстрація 1: N+1 — один запит за пристроями та по одному на кожен пристрій.
Console.WriteLine("\n--- Демонстрація N+1 ---");
SqlCommandCounter.Reset();
var devices = await repository.GetAllDevicesAsync();
foreach (var device in devices)
{
    var count = await repository.CountRecordsAsync(device.Id);
    Console.WriteLine($"{device.Name}: {count} показів");
}
Console.WriteLine($"SQL-команд: {SqlCommandCounter.Count} (очікується 1 + кількість пристроїв)");

// Демонстрація 2: проєкція — та сама інформація одним SQL-запитом.
Console.WriteLine("\n--- Демонстрація проєкції ---");
SqlCommandCounter.Reset();
var summaries = await repository.GetSummariesAsync();
foreach (var summary in summaries)
    Console.WriteLine($"{summary.Name}: {summary.RecordsCount} показів");
Console.WriteLine($"SQL-команд: {SqlCommandCounter.Count} (очікується 1)");

// Демонстрація 3: Include — пристрій разом із пов'язаними показами.
Console.WriteLine("\n--- Демонстрація Include ---");
if (summaries.Count > 0)
{
    SqlCommandCounter.Reset();
    var deviceWithRecords = await repository.GetDeviceWithRecordsAsync(summaries[0].Id);
    Console.WriteLine(
        $"{deviceWithRecords?.Name}: {deviceWithRecords?.Records.Count ?? 0} показів; " +
        $"SQL-команд: {SqlCommandCounter.Count}");
}
else
{
    Console.WriteLine("У базі немає пристроїв.");
}

// Демонстрація 4: CRUD на тимчасовому пристрої.
Console.WriteLine("\n--- Демонстрація CRUD ---");
var temporaryDevice = await repository.AddDeviceAsync("temp-sensor");
var renamed = await repository.RenameDeviceAsync(
    temporaryDevice.Id, "temp-sensor-renamed");
var deleted = await repository.DeleteDeviceAsync(temporaryDevice.Id);
Console.WriteLine($"Перейменування: {renamed}; видалення: {deleted}");

// Варіант 8, завдання А: статистика за напрямками вітру.
Console.WriteLine("\n--- Варіант 8 / Завдання А: статистика за напрямками ---");
SqlCommandCounter.Reset();
var directionStats = await repository.GetDirectionStatsAsync();
if (directionStats.Count == 0)
{
    Console.WriteLine("Показів для статистики немає.");
}
else
{
    foreach (var item in directionStats)
    {
        Console.WriteLine(
            $"{item.Direction}: кількість = {item.Count}, " +
            $"середня швидкість = {item.AverageSpeed:F2} м/с");
    }
}
Console.WriteLine($"SQL-команд: {SqlCommandCounter.Count}");

// Варіант 8, завдання Б: агрегована статистика для кожного пристрою
// за обраним напрямком. Запит повертає всі пристрої, навіть якщо збігів немає.
Console.WriteLine("\n--- Варіант 8 / Завдання Б: статистика пристроїв за напрямком ---");
const string selectedDirection = "N";
SqlCommandCounter.Reset();
var deviceDirectionStats = await repository.GetDeviceDirectionStatsAsync(selectedDirection);
foreach (var item in deviceDirectionStats)
{
    var average = item.AverageSpeed.HasValue
        ? $"{item.AverageSpeed.Value:F2} м/с"
        : "немає даних";

    Console.WriteLine(
        $"{item.DeviceName} (ID={item.DeviceId}): напрямок {selectedDirection}, " +
        $"кількість = {item.RecordsCount}, середня швидкість = {average}");
}
if (deviceDirectionStats.Count == 0)
    Console.WriteLine("У базі немає пристроїв.");
Console.WriteLine($"SQL-команд: {SqlCommandCounter.Count} (очікується 1)");
