using System.Text.Json;
using System.Text.Json.Serialization;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Entities;

public sealed class Spin
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string MachineId { get; private set; } = null!;
    public SpinStatus Status { get; private set; }
    public long WagerAmount { get; private set; }
    public long TotalWinAmount { get; private set; }
    public string GameConfigVersion { get; private set; } = null!;
    public string? FinalGridPayload { get; private set; }
    public string? WinningPaylinesPayload { get; private set; }
    public string IdempotencyKey { get; private set; } = null!;
    public int FreeSpinsAwarded { get; private set; }
    public int RemainingFreeSpins { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Spin() { } // EF Core

    public static Spin Create(Guid userId, string machineId, long wagerAmount, string idempotencyKey)
    {
        if (wagerAmount <= 0)
            throw new ArgumentException("Wager amount must be positive.", nameof(wagerAmount));
        if (string.IsNullOrWhiteSpace(machineId))
            throw new ArgumentException("Machine ID cannot be empty.", nameof(machineId));
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key cannot be empty.", nameof(idempotencyKey));

        return new Spin
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            MachineId = machineId,
            Status = SpinStatus.Pending,
            WagerAmount = wagerAmount,
            TotalWinAmount = 0,
            GameConfigVersion = "",
            IdempotencyKey = idempotencyKey,
            FreeSpinsAwarded = 0,
            RemainingFreeSpins = 0,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void PostWager()
    {
        if (Status != SpinStatus.Pending)
            throw new DomainException("INVALID_STATE", $"Cannot post wager from state {Status}.");

        Status = SpinStatus.WagerPosted;
    }

    public void Resolve(SpinOutcome outcome)
    {
        if (Status != SpinStatus.WagerPosted)
            throw new DomainException("INVALID_STATE", $"Cannot resolve from state {Status}.");

        TotalWinAmount = outcome.TotalWinAmount;
        GameConfigVersion = outcome.GameConfigVersion;
        var jsonOptions = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        FinalGridPayload = JsonSerializer.Serialize(outcome.Grid, jsonOptions);
        WinningPaylinesPayload = JsonSerializer.Serialize(outcome.WinningPaylines, jsonOptions);
        FreeSpinsAwarded = outcome.FreeSpinsAwarded;
        RemainingFreeSpins = outcome.FreeSpinsAwarded;

        Status = outcome.TotalWinAmount > 0 ? SpinStatus.ResolvedWin : SpinStatus.ResolvedLoss;
    }

    public void MarkFailed()
    {
        if (Status != SpinStatus.Pending && Status != SpinStatus.WagerPosted)
            throw new DomainException("INVALID_STATE", $"Cannot mark failed from state {Status}.");

        Status = SpinStatus.Failed;
    }

    public void MarkRefunded()
    {
        if (Status != SpinStatus.Failed)
            throw new DomainException("INVALID_STATE", $"Cannot mark refunded from state {Status}.");

        Status = SpinStatus.Refunded;
    }
}
