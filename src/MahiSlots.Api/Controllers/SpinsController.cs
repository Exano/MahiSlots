using System.Security.Claims;
using MahiSlots.Application.Spins;
using MahiSlots.Core.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MahiSlots.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/spins")]
public sealed class SpinsController : ControllerBase
{
    private const long MinWager = 1;
    private const long MaxWager = 10_000;

    private readonly IMediator _mediator;

    public SpinsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<SpinResultDto>> ExecuteSpin(
        [FromBody] ExecuteSpinRequest request, CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (request.WagerAmount < MinWager || request.WagerAmount > MaxWager)
            return BadRequest(new { errorCode = "INVALID_WAGER", message = $"Wager must be between {MinWager} and {MaxWager}." });

        if (string.IsNullOrWhiteSpace(request.MachineId))
            return BadRequest(new { errorCode = "INVALID_MACHINE", message = "MachineId is required." });

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            return BadRequest(new { errorCode = "INVALID_IDEMPOTENCY_KEY", message = "IdempotencyKey is required." });

        try
        {
            var result = await _mediator.Send(new ExecuteSpinCommand(
                userId, request.MachineId, request.WagerAmount, request.IdempotencyKey), ct);
            return Ok(result);
        }
        catch (DomainException ex) when (ex.Code == "INSUFFICIENT_BALANCE")
        {
            return UnprocessableEntity(new { errorCode = ex.Code, message = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<SpinHistoryResult>> GetHistory(
        [FromQuery] DateTime? before, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (limit is < 1 or > 100)
            return BadRequest(new { errorCode = "INVALID_LIMIT", message = "Limit must be between 1 and 100." });

        var result = await _mediator.Send(new GetSpinHistoryQuery(userId, before, limit), ct);
        return Ok(result);
    }
}

public sealed record ExecuteSpinRequest(string MachineId, long WagerAmount, string IdempotencyKey);
