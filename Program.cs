using IoTTelemetryLab.Models;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Processing;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Тип датчика та його ідентифікатор
const string deviceId = "WIND-001";
const SensorType sensorType = SensorType.WindSpeed;

// Генерація сирих даних
var rawData = TelemetryGenerator.GenerateRawBatch(
    deviceId,
    count: 100,
    minValue: 0,
    maxValue: 35);

Console.WriteLine("=== ГЕНЕРАЦІЯ ТЕЛЕМЕТРІЇ ===");
Console.WriteLine($"Отримано показів: {rawData.Count}");

// Очищення даних
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();

Console.WriteLine("\n=== ОЧИЩЕННЯ ===");
Console.WriteLine($"Після очищення: {cleaned.Count}");
Console.WriteLine($"Видалено: {rawData.Count - cleaned.Count}");

// Визначення статусів
Console.WriteLine("\n=== СТАТУСИ ДАТЧИКА ===");

foreach (var reading in cleaned)
{
    var status = StatusEvaluator.Evaluate(
        sensorType,
        reading.Value);

    Console.WriteLine(
        $"Швидкість: {reading.Value:F2} м/с | Статус: {status}");
}

// Загальна статистика
double average = cleaned.Average(r => r.Value);
double min = cleaned.Min(r => r.Value);
double max = cleaned.Max(r => r.Value);

Console.WriteLine("\n=== ЗАГАЛЬНА АНАЛІТИКА ===");
Console.WriteLine($"Середня швидкість: {average:F2} м/с");
Console.WriteLine($"Мінімальна швидкість: {min:F2} м/с");
Console.WriteLine($"Максимальна швидкість: {max:F2} м/с");

// Підрахунок статусів
int normalCount = TelemetryAnalytics.CountByStatus(
    cleaned, sensorType, SafetyStatus.Normal);

int warningCount = TelemetryAnalytics.CountWarningReadings(
    cleaned, sensorType);

int criticalCount = TelemetryAnalytics.CountByStatus(
    cleaned, sensorType, SafetyStatus.Critical);

Console.WriteLine("\n=== КІЛЬКІСТЬ СТАТУСІВ ===");
Console.WriteLine($"Normal: {normalCount}");
Console.WriteLine($"Warning: {warningCount}");
Console.WriteLine($"Critical: {criticalCount}");

// Індивідуальне завдання
Console.WriteLine("\n=== ІНДИВІДУАЛЬНЕ ЗАВДАННЯ ===");
Console.WriteLine(
    $"Кількість показів у діапазоні Warning: {warningCount}");

// П'ять найбільших показів
Console.WriteLine("\n=== ТОП-5 ШВИДКОСТЕЙ ВІТРУ ===");

foreach (var reading in TelemetryAnalytics.TopReadings(cleaned, 5))
{
    Console.WriteLine($"{reading.Value:F2} м/с");
}