using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mottu.Api.Contracts;
using Mottu.Domain.Entities;
using Mottu.Domain.Entities.Enum;
using Mottu.Infrastructure.Data;

namespace Mottu.Api.Controllers;

[ApiController]
[Route("rentals")]
public class RentalsController : ControllerBase
{
    private readonly MottuDbContext _db;
    public RentalsController(MottuDbContext db) => _db = db;

    // helpers
    private static DateTime TodayInBrazil()
    {
        // cross-plat: tenta IANA e Windows
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            return TimeZoneInfo.ConvertTime(DateTime.UtcNow, tz).Date;
        }
        catch
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            return TimeZoneInfo.ConvertTime(DateTime.UtcNow, tz).Date;
        }
    }
    private static decimal GetDailyRate(int plan) => plan switch
    {
        7 => 30m,
        15 => 28m,
        30 => 22m,
        45 => 20m,
        50 => 18m,
        _ => throw new ArgumentOutOfRangeException(nameof(plan), "Invalid plan")
    };

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RentalCreateRequest req, CancellationToken ct)
    {
        // valida plano
        if (req.Plan is not (7 or 15 or 30 or 45 or 50))
            return UnprocessableEntity(new { error = "invalid_plan" });

        // existe courier e moto?
        var courier = await _db.Couriers.FirstOrDefaultAsync(c => c.Id == req.CourierId, ct);
        if (courier is null) return NotFound(new { error = "courier_not_found" });

        var moto = await _db.Motorcycles.FirstOrDefaultAsync(m => m.Id == req.MotorcycleId, ct);
        if (moto is null) return NotFound(new { error = "motorcycle_not_found" });

        // CNH precisa ter categoria A
        if (courier.CnhType is not CnhType.A and not CnhType.A_PLUS_B)
            return UnprocessableEntity(new { error = "courier_not_allowed_cnh" });

        // exclusividade: 1 locação ativa por moto e por entregador
        var hasActiveForMoto = await _db.Rentals.AnyAsync(r => r.MotorcycleId == req.MotorcycleId && r.Status == RentalStatus.ACTIVE, ct);
        if (hasActiveForMoto) return UnprocessableEntity(new { error = "motorcycle_already_rented" });

        var hasActiveForCourier = await _db.Rentals.AnyAsync(r => r.CourierId == req.CourierId && r.Status == RentalStatus.ACTIVE, ct);
        if (hasActiveForCourier) return UnprocessableEntity(new { error = "courier_already_has_active_rental" });

        // datas: start = hoje+1 (Brasil), expectedEnd = start + plan-1
        var brazilToday = TodayInBrazil();
        var start = brazilToday.AddDays(1);
        var expectedEnd = start.AddDays(req.Plan - 1);

        var entity = new Rental
        {
            Id = Guid.NewGuid(),
            CourierId = req.CourierId,
            MotorcycleId = req.MotorcycleId,
            PlanDays = req.Plan,
            DailyRate = GetDailyRate(req.Plan),
            StartDate = start,
            ExpectedEndDate = expectedEnd,
            EndDate = null,
            Status = RentalStatus.ACTIVE,
            TotalCost = null
        };

        _db.Rentals.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Created($"/rentals/{entity.Id}", entity);
    }
}
