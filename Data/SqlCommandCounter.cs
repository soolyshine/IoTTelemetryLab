namespace IoTTelemetryLab.Data;

// Діагностичний лічильник фактично виконаних EF Core SQL-команд.
public static class SqlCommandCounter
{
    public static int Count { get; private set; }

    public static void Reset() => Count = 0;

    public static void OnLog(string message)
    {
        if (message.Contains("Executed DbCommand", StringComparison.Ordinal))
            Count++;
    }
}
