using MahiSlots.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/jackpot")]
public sealed class JackpotController : ControllerBase
{
    private readonly AppDbContext _db;

    public JackpotController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<JackpotResponse>> GetJackpot(CancellationToken ct)
    {
        var pool = await _db.JackpotPool.FirstOrDefaultAsync(ct);
        var value = pool?.CurrentValue ?? 10_000_00; // Default starting value: $10,000.00 in cents
        var updatedAt = pool?.UpdatedAt ?? DateTime.UtcNow;

        return Ok(new JackpotResponse(value, updatedAt));
    }
}

public sealed record JackpotResponse(long CurrentValue, DateTime UpdatedAt);
