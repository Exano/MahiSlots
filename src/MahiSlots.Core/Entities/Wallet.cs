using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;

namespace MahiSlots.Core.Entities;

public sealed class Wallet
{
    public const long TopOffAmount = 1_000;
    public const long TopOffThreshold = 200;
    public static readonly TimeSpan TopOffCooldown = TimeSpan.FromMinutes(15);

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public long CurrentBalance { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? LastTopOffAt { get; private set; }

    private Wallet() { } // EF Core

    public static Wallet Create(Guid userId)
    {
        return new Wallet
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CurrentBalance = 0,
            UpdatedAt = DateTime.UtcNow,
            LastTopOffAt = null
        };
    }

    public bool CanTopOff()
    {
        if (CurrentBalance >= TopOffThreshold)
            return false;

        if (LastTopOffAt is not null && DateTime.UtcNow - LastTopOffAt.Value < TopOffCooldown)
            return false;

        return true;
    }

    public WalletLedgerEntry TopOff(string? idempotencyKey = null)
    {
        if (!CanTopOff())
            throw new DomainException("TOP_OFF_NOT_ALLOWED",
                "Top-off not allowed. Balance must be below 200 and 15-minute cooldown must have elapsed.");

        var balanceBefore = CurrentBalance;
        CurrentBalance += TopOffAmount;
        UpdatedAt = DateTime.UtcNow;
        LastTopOffAt = DateTime.UtcNow;

        return WalletLedgerEntry.Create(
            Id, LedgerEventType.TopOff, TopOffAmount, balanceBefore, CurrentBalance,
            idempotencyKey: idempotencyKey);
    }

    public WalletLedgerEntry Debit(long amount, LedgerEventType eventType, Guid? spinId = null, Guid? adminAdjustmentId = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Debit amount must be positive.", nameof(amount));

        if (CurrentBalance < amount)
            throw new DomainException("INSUFFICIENT_BALANCE", "Wallet balance is insufficient.");

        var balanceBefore = CurrentBalance;
        CurrentBalance -= amount;
        UpdatedAt = DateTime.UtcNow;

        return WalletLedgerEntry.Create(
            Id, eventType, -amount, balanceBefore, CurrentBalance, spinId, adminAdjustmentId);
    }

    public WalletLedgerEntry Credit(long amount, LedgerEventType eventType, Guid? spinId = null, Guid? adminAdjustmentId = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Credit amount must be positive.", nameof(amount));

        var balanceBefore = CurrentBalance;
        CurrentBalance += amount;
        UpdatedAt = DateTime.UtcNow;

        return WalletLedgerEntry.Create(
            Id, eventType, amount, balanceBefore, CurrentBalance, spinId, adminAdjustmentId);
    }
}
