using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;

namespace MahiSlots.Core.Entities;

public sealed class WalletLedgerEntry
{
    public Guid Id { get; private set; }
    public Guid WalletId { get; private set; }
    public LedgerEventType EventType { get; private set; }
    public long Amount { get; private set; }
    public long BalanceBefore { get; private set; }
    public long BalanceAfter { get; private set; }
    public Guid? SpinId { get; private set; }
    public Guid? AdminAdjustmentId { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private WalletLedgerEntry() { } // EF Core

    public static WalletLedgerEntry Create(
        Guid walletId,
        LedgerEventType eventType,
        long amount,
        long balanceBefore,
        long balanceAfter,
        Guid? spinId = null,
        Guid? adminAdjustmentId = null,
        string? idempotencyKey = null)
    {
        if (amount == 0)
            throw new DomainException("ZERO_AMOUNT", "Ledger entry amount cannot be zero.");

        return new WalletLedgerEntry
        {
            Id = Guid.NewGuid(),
            WalletId = walletId,
            EventType = eventType,
            Amount = amount,
            BalanceBefore = balanceBefore,
            BalanceAfter = balanceAfter,
            SpinId = spinId,
            AdminAdjustmentId = adminAdjustmentId,
            IdempotencyKey = idempotencyKey,
            CreatedAt = DateTime.UtcNow
        };
    }
}
