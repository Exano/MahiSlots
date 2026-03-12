namespace MahiSlots.Core.Entities;

public sealed class AdminAdjustment
{
    public Guid Id { get; private set; }
    public Guid AdminUserId { get; private set; }
    public Guid TargetWalletId { get; private set; }
    public long Amount { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private AdminAdjustment() { } // EF Core

    public static AdminAdjustment Create(Guid adminUserId, Guid targetWalletId, long amount, string reason)
    {
        if (amount == 0)
            throw new ArgumentException("Adjustment amount cannot be zero.", nameof(amount));

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required for admin adjustments.", nameof(reason));

        return new AdminAdjustment
        {
            Id = Guid.NewGuid(),
            AdminUserId = adminUserId,
            TargetWalletId = targetWalletId,
            Amount = amount,
            Reason = reason,
            CreatedAt = DateTime.UtcNow,
        };
    }
}
