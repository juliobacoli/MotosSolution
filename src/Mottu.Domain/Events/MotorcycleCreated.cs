namespace Mottu.Domain.Events;

public record MotorcycleCreated(
    Guid Id,
    string Identifier,
    int Year,
    string Model,
    string Plate,
    DateTime CreatedAtUtc
);