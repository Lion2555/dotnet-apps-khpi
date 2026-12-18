// Validation/CreateReadingRequestValidator.cs
using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Settings;
using Microsoft.Extensions.Options;

namespace IoTTelemetryLab.Validation;

public class CreateReadingRequestValidator : AbstractValidator<CreateReadingRequest>
{
    private static readonly string[] AllowedRooms = { "Кухня", "Склад", "Коридор" };

    public CreateReadingRequestValidator(IOptions<TelemetrySettings> options)
    {
        var limits = options.Value;

        RuleFor(x => x.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Значення показу обов'язкове.")
            .InclusiveBetween(limits.MinValue, limits.MaxValue)
                .WithMessage("Значення показу має бути від {From} до {To}.");

        RuleFor(x => x.Timestamp)
            .Must(ts => ts <= DateTime.UtcNow.AddMinutes(1))
            .When(x => x.Timestamp.HasValue)
            .WithMessage("Час показу не може бути в майбутньому.");

        // Варіант 7 — Завдання А: валідація поля Room
        RuleFor(x => x.Room)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Приміщення обов'язкове.")
            .Must(r => r is not null && AllowedRooms.Contains(r))
                .WithMessage("Приміщення має бути одним із значень: Кухня, Склад, Коридор.");
    }
}