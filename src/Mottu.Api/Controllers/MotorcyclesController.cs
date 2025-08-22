using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mottu.Domain.Entities;
using Mottu.Domain.Events;
using Mottu.Infrastructure.Data;

namespace Mottu.Api.Controllers;

[ApiController]
[Route("motorcycles")]
public class MotorcyclesController : ControllerBase
{
    private readonly MottuDbContext _db;
    private readonly IPublishEndpoint _publisher;

    public MotorcyclesController(MottuDbContext db, IPublishEndpoint publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Motorcycle input, CancellationToken ct)
    {
        // placa única
        var exists = await _db.Motorcycles.AnyAsync(m => m.Plate == input.Plate, ct);
        if (exists) return Conflict(new { error = "plate_already_exists" });

        input.Id = Guid.NewGuid();
        input.CreatedAt = DateTime.UtcNow;
        _db.Motorcycles.Add(input);
        await _db.SaveChangesAsync(ct);

        // publica evento após persistência
        await _publisher.Publish(new MotorcycleCreated(
            input.Id, input.Identifier, input.Year, input.Model, input.Plate, input.CreatedAt
        ), ct);

        // 201 com Location (ajuste o body depois para casar 100% com o Swagger)
        return Created($"/motorcycles/{input.Id}", input);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? plate, CancellationToken ct)
    {
        var q = _db.Motorcycles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(plate))
            q = q.Where(m => m.Plate == plate);

        var data = await q.OrderByDescending(m => m.CreatedAt).ToListAsync(ct);
        return Ok(data);
    }

    public record UpdatePlateRequest(string Plate);

    [HttpPatch("{id:guid}/plate")]
    public async Task<IActionResult> UpdatePlate(Guid id, [FromBody] UpdatePlateRequest req, CancellationToken ct)
    {
        var moto = await _db.Motorcycles.FindAsync([id], ct);
        if (moto is null) return NotFound();

        var dup = await _db.Motorcycles.AnyAsync(m => m.Plate == req.Plate && m.Id != id, ct);
        if (dup) return Conflict(new { error = "plate_already_exists" });

        moto.Plate = req.Plate;
        await _db.SaveChangesAsync(ct);
        return Ok(moto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var moto = await _db.Motorcycles.FindAsync([id], ct);
        if (moto is null) return NotFound();

        var hasRentals = await _db.Rentals.AnyAsync(r => r.MotorcycleId == id, ct);
        if (hasRentals) return UnprocessableEntity(new { error = "has_rentals" });

        _db.Remove(moto);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}