using System.Security.Claims;
using System.Text.Encodings.Web;
using MahiSlots.Core.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace MahiSlots.Api.Authentication;

public sealed class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private const string CookieName = "MahiSlots.Session";
    private readonly ISessionRepository _sessionRepository;

    public SessionAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISessionRepository sessionRepository)
        : base(options, logger, encoder)
    {
        _sessionRepository = sessionRepository;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Cookies.TryGetValue(CookieName, out var sessionIdStr)
            || !Guid.TryParse(sessionIdStr, out var sessionId))
        {
            return AuthenticateResult.NoResult();
        }

        var session = await _sessionRepository.GetByIdAsync(sessionId, Context.RequestAborted);

        if (session is null || !session.IsValid())
            return AuthenticateResult.Fail("Invalid or expired session.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString()),
            new Claim("SessionId", session.Id.ToString())
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
