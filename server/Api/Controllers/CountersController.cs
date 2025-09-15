using Api.Contracts;
using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountersController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<CounterReadDto>> GetById(string id, CancellationToken ct)
    {
        var c = await db.Counters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFound();
        return Ok(new CounterReadDto(c.Id, c.Value, c.CreatedAt));
    }

    [HttpPost]
    public async Task<ActionResult<CounterReadDto>> Create([FromBody] CreateCounterDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (await db.Counters.AnyAsync(x => x.Id == dto.Id, ct)) return Conflict("Counter already exists.");
        var c = new Counter { Id = dto.Id, Value = 0, CreatedAt = DateTimeOffset.UtcNow };
        db.Counters.Add(c);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new CounterReadDto(c.Id, c.Value, c.CreatedAt));
    }

    [HttpPost("{id}/increment")]
    public async Task<ActionResult<CounterReadDto>> Increment(string id, [FromBody] IncrementDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var c = await db.Counters.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFound();
        c.Value += dto.Step;
        await db.SaveChangesAsync(ct);
        return Ok(new CounterReadDto(c.Id, c.Value, c.CreatedAt));
    }

    [HttpPost("{id}/set")]
    public async Task<ActionResult<CounterReadDto>> Set(string id, [FromBody] SetDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var c = await db.Counters.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFound();
        c.Value = dto.Value;
        await db.SaveChangesAsync(ct);
        return Ok(new CounterReadDto(c.Id, c.Value, c.CreatedAt));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var c = await db.Counters.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFound();
        db.Counters.Remove(c);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
