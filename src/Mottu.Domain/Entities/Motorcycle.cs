namespace Mottu.Domain.Entities;

public class Motorcycle
{
    public Guid Id { get; set; }
    public string Identifier { get; set; } = default!;
    public int Year { get; set; }
    public string Model { get; set; } = default!;
    public string Plate { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}