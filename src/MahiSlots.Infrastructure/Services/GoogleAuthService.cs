using MahiSlots.Core.Interfaces;
using Google.Apis.Auth;

namespace MahiSlots.Infrastructure.Services;

public sealed class GoogleAuthService : IAuthService
{
    private readonly string _clientId;

    public GoogleAuthService(string clientId)
    {
        _clientId = clientId;
    }

    public async Task<GoogleUserInfo> ExchangeGoogleCodeAsync(string idToken, CancellationToken ct)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken,
            new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _clientId }
            });

        return new GoogleUserInfo(
            Subject: payload.Subject,
            Email: payload.Email,
            Name: payload.Name ?? payload.Email);
    }
}
