using Mottu.Domain.Entities.Enum;

namespace Mottu.Domain.Entities;

public class Rental
{
    public Guid Id { get; set; }
    public Guid CourierId { get; set; }
    public Guid MotorcycleId { get; set; }
    public int PlanDays { get; set; }
    public decimal DailyRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public DateTime? EndDate { get; set; }
    public RentalStatus Status { get; set; } = RentalStatus.ACTIVE;
    public decimal? TotalCost { get; set; }
}