using MahiSlots.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MahiSlots.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("google/exchange")]
    public async Task<ActionResult<ExchangeGoogleAuthResult>> ExchangeGoogleAuth(
        [FromBody] GoogleExchangeRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ExchangeGoogleAuthCommand(request.IdToken), ct);

        Response.Cookies.Append("MahiSlots.Session", result.SessionId.ToString(), new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });

        return Ok(result);
    }
}

public sealed record GoogleExchangeRequest(string IdToken);
