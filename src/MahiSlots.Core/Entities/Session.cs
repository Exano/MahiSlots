namespace MahiSlots.Core.Entities;

public sealed class Session
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime IssuedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    private Session() { } // EF Core

    public static Session Create(Guid userId, TimeSpan lifetime)
    {
        var now = DateTime.UtcNow;
        return new Session
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            IssuedAt = now,
            ExpiresAt = now + lifetime,
            RevokedAt = null
        };
    }

    public bool IsValid() => RevokedAt is null && DateTime.UtcNow < ExpiresAt;

    public void Revoke()
    {
        if (RevokedAt is not null)
            return;

        RevokedAt = DateTime.UtcNow;
    }
}
