namespace Mottu.Domain.Entities;

public class MotorcycleCreatedEvent2024
{
    public Guid Id { get; set; }
    public string Payload { get; set; } = default!;
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}