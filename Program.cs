using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Monitoring;
using IoTTelemetryLab.Monitoring.Subscribers;
using IoTTelemetryLab.Processing;

Console.OutputEncoding = Encoding.UTF8;
const SensorType sensorType = SensorType.Ph;
const string deviceId = "PH-001";

// Завдання А: реєстрація класу-стратегії.
var registry = EvaluatorSetup.CreateDefaultRegistry();
registry.Register(sensorType, new PhEvaluator());

// Генерація pH у діапазоні 0–14 (обрано для демонстрації всіх статусів).
var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, 100, 0, 14);
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine("=== ГЕНЕРАЦІЯ ТА ОЧИЩЕННЯ ===");
Console.WriteLine($"Отримано: {rawData.Count}, коректних: {cleaned.Count}");

Console.WriteLine("\n=== ЗАВДАННЯ А: СТРАТЕГІЯ pH ===");
foreach (double value in new[] { 5.0, 5.5, 6.0, 7.0, 8.0, 8.5, 9.0 })
    Console.WriteLine($"pH {value:F1}: {registry.Evaluate(sensorType, value)}");

// Завдання Б: реєстрація еквівалентної лямбди.
var delegateRegistry = EvaluatorSetup.CreateDefaultRegistry();
delegateRegistry.Register(sensorType, value => value switch
{
    < 5.5 or > 8.5 => SafetyStatus.Critical,
    < 6.0 or > 8.0 => SafetyStatus.Warning,
    _ => SafetyStatus.Normal
});

bool identical = cleaned.All(r =>
    registry.Evaluate(sensorType, r.Value) ==
    delegateRegistry.Evaluate(sensorType, r.Value));
Console.WriteLine("\n=== ЗАВДАННЯ Б: FUNC ===");
Console.WriteLine($"Клас і Func дають однакові результати: {identical}");

// Монітор та три незалежні підписники.
var monitor = new TelemetryMonitor(registry, sensorType);
var alerts = new ConsoleAlertSubscriber();
var counter = new CriticalCounterSubscriber();
var timeSubscriber = new CriticalTimeSubscriber();
monitor.OnStatusEvaluated += alerts.OnStatusEvaluated;
monitor.OnStatusEvaluated += counter.OnStatusEvaluated;
monitor.OnStatusEvaluated += timeSubscriber.OnStatusEvaluated;

Console.WriteLine("\n=== МОНІТОРИНГ ТА ПРОМІЖКИ МІЖ CRITICAL ===");
monitor.ProcessBatch(cleaned);

int postCount = TelemetryAnalytics.CountByStatus(
    cleaned, sensorType, SafetyStatus.Critical, registry);
Console.WriteLine("\n=== ПІДСУМКИ ===");
Console.WriteLine($"Critical через подію: {counter.CriticalCount}");
Console.WriteLine($"Critical через LINQ: {postCount}");
Console.WriteLine($"Результати збігаються: {counter.CriticalCount == postCount}");
