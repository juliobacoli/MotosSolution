using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mottu.Api.Contracts;
using Mottu.Domain.Entities;
using Mottu.Domain.Entities.Enum;
using Mottu.Infrastructure.Data;

[ApiController]
[Route("couriers")]
public class CouriersController : ControllerBase
{
    private readonly MottuDbContext _db;
    public CouriersController(MottuDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CourierCreateRequest req, CancellationToken ct)
    {
        // unicidades
        if (await _db.Couriers.AnyAsync(c => c.Cnpj == req.Cnpj, ct))
            return Conflict(new { error = "cnpj_already_exists" });

        if (await _db.Couriers.AnyAsync(c => c.CnhNumber == req.CnhNumber, ct))
            return Conflict(new { error = "cnh_number_already_exists" });

        var type = req.CnhType switch
        {
            "A" => CnhType.A,
            "B" => CnhType.B,
            "A+B" => CnhType.A_PLUS_B,
            _ => throw new ArgumentOutOfRangeException(nameof(req.CnhType))
        };

        var entity = new Courier
        {
            Id = Guid.NewGuid(),
            Identifier = req.Identifier,
            Name = req.Name,
            Cnpj = req.Cnpj,
            BirthDate = req.BirthDate,
            CnhNumber = req.CnhNumber,
            CnhType = type,
            CreatedAt = DateTime.UtcNow
        };

        _db.Couriers.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Created($"/couriers/{entity.Id}", entity);
    }
}