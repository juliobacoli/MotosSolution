using Mottu.Domain.Entities.Enum;

namespace Mottu.Domain.Entities;

public class Courier
{
    public Guid Id { get; set; }
    public string Identifier { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Cnpj { get; set; } = default!;
    public DateTime BirthDate { get; set; }
    public string CnhNumber { get; set; } = default!;
    public CnhType CnhType { get; set; }
    public string? CnhImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}