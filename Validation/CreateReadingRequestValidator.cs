using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Settings;
using Microsoft.Extensions.Options;

namespace IoTTelemetryLab.Validation;

public class CreateReadingRequestValidator : AbstractValidator<CreateReadingRequest>
{
    private static readonly string[] AllowedDirections = { "N", "E", "S", "W" };

    public CreateReadingRequestValidator(IOptions<TelemetrySettings> options)
    {
        var limits = options.Value;
        RuleFor(x => x.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Значення показу обов'язкове.")
            .Must(value => value.HasValue && value.Value >= limits.MinValue && value.Value <= limits.MaxValue)
            .WithMessage($"Значення показу має бути від {limits.MinValue} до {limits.MaxValue}.");

        RuleFor(x => x.Timestamp)
            .Must(ts => ts <= DateTime.UtcNow.AddMinutes(1))
            .When(x => x.Timestamp.HasValue)
            .WithMessage("Час показу не може бути в майбутньому.");

        RuleFor(x => x.Direction)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Напрямок вітру обов'язковий.")
            .Must(d => d is not null && AllowedDirections.Contains(d))
            .WithMessage("Напрямок має бути одним із значень: N, E, S, W.");
    }
}
