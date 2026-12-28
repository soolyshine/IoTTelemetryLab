using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public static class EvaluatorSetup
{
    public static SensorEvaluatorRegistry CreateDefaultRegistry()
    {
        var registry = new SensorEvaluatorRegistry();
        registry.Register(SensorType.WindSpeed, new WindSpeedEvaluator());
        return registry;
    }
}
