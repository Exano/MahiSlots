using System.Security.Claims;
using MahiSlots.Application.Wallet;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MahiSlots.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/wallet")]
public sealed class WalletController : ControllerBase
{
    private readonly IMediator _mediator;

    public WalletController(IMediator mediator) => _mediator = mediator;

    [HttpPost("top-off")]
    public async Task<ActionResult<TopOffResult>> TopOff(
        [FromBody] TopOffRequest request, CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _mediator.Send(new TopOffWalletCommand(userId, request.IdempotencyKey), ct);
        return Ok(result);
    }

    [HttpGet("ledger")]
    public async Task<ActionResult<WalletLedgerResult>> GetLedger(
        [FromQuery] DateTime? before, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (limit is < 1 or > 100)
            return BadRequest(new { errorCode = "INVALID_LIMIT", message = "Limit must be between 1 and 100." });

        var result = await _mediator.Send(new GetWalletLedgerQuery(userId, before, limit), ct);
        return Ok(result);
    }
}

public sealed record TopOffRequest(string IdempotencyKey);
