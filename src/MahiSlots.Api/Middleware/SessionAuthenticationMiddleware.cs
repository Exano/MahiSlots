using System.Security.Claims;
using MahiSlots.Core.Interfaces;

namespace MahiSlots.Api.Middleware;

public sealed class SessionAuthenticationMiddleware
{
    private const string CookieName = "MahiSlots.Session";
    private readonly RequestDelegate _next;

    public SessionAuthenticationMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ISessionRepository sessionRepository)
    {
        if (context.Request.Cookies.TryGetValue(CookieName, out var sessionIdStr)
            && Guid.TryParse(sessionIdStr, out var sessionId))
        {
            var session = await sessionRepository.GetByIdAsync(sessionId, context.RequestAborted);

            if (session is not null && session.IsValid())
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString()),
                    new Claim("SessionId", session.Id.ToString())
                };
                context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Session"));
            }
        }

        await _next(context);
    }
}
