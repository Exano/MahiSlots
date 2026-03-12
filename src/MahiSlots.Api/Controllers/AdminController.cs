using System.Security.Claims;
using MahiSlots.Application.Admin;
using MahiSlots.Application.Reconciliation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MahiSlots.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ReconciliationService _reconciliation;

    public AdminController(IMediator mediator, ReconciliationService reconciliation)
    {
        _mediator = mediator;
        _reconciliation = reconciliation;
    }

    [HttpPost("wallet-adjustments")]
    public async Task<ActionResult<AdjustWalletResult>> AdjustWallet(
        [FromBody] AdjustWalletRequest request, CancellationToken ct)
    {
        var adminUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (request.Amount == 0)
            return BadRequest(new { errorCode = "INVALID_AMOUNT", message = "Amount cannot be zero." });

        if (string.IsNullOrWhiteSpace(request.Reason))
            return BadRequest(new { errorCode = "INVALID_REASON", message = "Reason is required." });

        try
        {
            var result = await _mediator.Send(new AdjustWalletCommand(
                adminUserId, request.TargetUserId, request.Amount, request.Reason), ct);
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
    [HttpPost("reconciliation")]
    public async Task<ActionResult<ReconciliationResult>> RunReconciliation(CancellationToken ct)
    {
        var result = await _reconciliation.ReconcileAsync(ct);
        return Ok(result);
    }
}

public sealed record AdjustWalletRequest(Guid TargetUserId, long Amount, string Reason);
