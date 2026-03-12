namespace MahiSlots.Core.Entities;

public sealed class ExternalIdentity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Provider { get; private set; } = null!;
    public string ProviderSubject { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private ExternalIdentity() { } // EF Core

    public static ExternalIdentity Create(Guid userId, string provider, string providerSubject)
    {
        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException("Provider cannot be empty.", nameof(provider));
        if (string.IsNullOrWhiteSpace(providerSubject))
            throw new ArgumentException("Provider subject cannot be empty.", nameof(providerSubject));

        return new ExternalIdentity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Provider = provider,
            ProviderSubject = providerSubject,
            CreatedAt = DateTime.UtcNow
        };
    }
}
