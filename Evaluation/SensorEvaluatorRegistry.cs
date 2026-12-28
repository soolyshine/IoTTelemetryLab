using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> _evaluators = new();

    public void Register(SensorType type, ISensorEvaluator evaluator)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        _evaluators[type] = evaluator;
    }

    public void Register(SensorType type, Func<double, SafetyStatus> evaluatorFunc)
    {
        ArgumentNullException.ThrowIfNull(evaluatorFunc);
        Register(type, new DelegateEvaluator(evaluatorFunc));
    }

    public SafetyStatus Evaluate(SensorType type, double value)
    {
        if (!_evaluators.TryGetValue(type, out var evaluator))
            throw new ArgumentException($"Оцінювач не зареєстрований: {type}", nameof(type));

        return evaluator.Evaluate(value);
    }

    private sealed class DelegateEvaluator : ISensorEvaluator
    {
        private readonly Func<double, SafetyStatus> _func;
        public DelegateEvaluator(Func<double, SafetyStatus> func) => _func = func;
        public SafetyStatus Evaluate(double value) => _func(value);
    }
}
