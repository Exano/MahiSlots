using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;

namespace MahiSlots.Core.Tests;

public sealed class WalletLedgerEntryTests
{
    [Fact]
    public void Create_WithValidAmount_Succeeds()
    {
        var entry = WalletLedgerEntry.Create(
            Guid.NewGuid(), LedgerEventType.TopOff, 1000, 0, 1000);

        entry.Amount.Should().Be(1000);
        entry.BalanceBefore.Should().Be(0);
        entry.BalanceAfter.Should().Be(1000);
    }

    [Fact]
    public void Create_WithZeroAmount_Throws()
    {
        var act = () => WalletLedgerEntry.Create(
            Guid.NewGuid(), LedgerEventType.TopOff, 0, 0, 0);

        act.Should().Throw<DomainException>()
            .Which.Code.Should().Be("ZERO_AMOUNT");
    }

    [Fact]
    public void Create_WithNegativeAmount_Succeeds()
    {
        var entry = WalletLedgerEntry.Create(
            Guid.NewGuid(), LedgerEventType.SpinBet, -100, 1000, 900);

        entry.Amount.Should().Be(-100);
    }

    [Fact]
    public void Create_SetsSpinIdWhenProvided()
    {
        var spinId = Guid.NewGuid();
        var entry = WalletLedgerEntry.Create(
            Guid.NewGuid(), LedgerEventType.SpinBet, -100, 1000, 900, spinId);

        entry.SpinId.Should().Be(spinId);
    }
}
