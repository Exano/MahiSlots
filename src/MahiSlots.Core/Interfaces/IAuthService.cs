namespace MahiSlots.Core.Interfaces;

public sealed record GoogleUserInfo(string Subject, string Email, string Name);

public interface IAuthService
{
    Task<GoogleUserInfo> ExchangeGoogleCodeAsync(string authCode, CancellationToken ct);
}
