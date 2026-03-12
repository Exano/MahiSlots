using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;

namespace MahiSlots.Core.Tests;

public sealed class WalletTests
{
    [Fact]
    public void Create_SetsZeroBalance()
    {
        var wallet = Wallet.Create(Guid.NewGuid());

        wallet.CurrentBalance.Should().Be(0);
        wallet.LastTopOffAt.Should().BeNull();
    }

    [Fact]
    public void TopOff_WhenBalanceBelowThreshold_AddsCredits()
    {
        var wallet = Wallet.Create(Guid.NewGuid());

        var entry = wallet.TopOff();

        wallet.CurrentBalance.Should().Be(Wallet.TopOffAmount);
        entry.Amount.Should().Be(Wallet.TopOffAmount);
        entry.EventType.Should().Be(LedgerEventType.TopOff);
        entry.BalanceBefore.Should().Be(0);
        entry.BalanceAfter.Should().Be(Wallet.TopOffAmount);
    }

    [Fact]
    public void TopOff_WhenBalanceAtOrAboveThreshold_Throws()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff(); // Balance is now 1000

        var act = () => wallet.TopOff();

        act.Should().Throw<DomainException>()
            .Which.Code.Should().Be("TOP_OFF_NOT_ALLOWED");
    }

    [Fact]
    public void TopOff_WithinCooldown_Throws()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff();

        // Debit to get below threshold
        wallet.Debit(900, LedgerEventType.SpinBet);

        // Now balance is 100 (below threshold) but cooldown not elapsed
        var act = () => wallet.TopOff();

        act.Should().Throw<DomainException>()
            .Which.Code.Should().Be("TOP_OFF_NOT_ALLOWED");
    }

    [Fact]
    public void CanTopOff_WhenBelowThresholdAndNoCooldown_ReturnsTrue()
    {
        var wallet = Wallet.Create(Guid.NewGuid());

        wallet.CanTopOff().Should().BeTrue();
    }

    [Fact]
    public void CanTopOff_WhenAboveThreshold_ReturnsFalse()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff();

        wallet.CanTopOff().Should().BeFalse();
    }

    [Fact]
    public void Debit_ReducesBalance()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff();

        var entry = wallet.Debit(100, LedgerEventType.SpinBet);

        wallet.CurrentBalance.Should().Be(900);
        entry.Amount.Should().Be(-100);
        entry.BalanceBefore.Should().Be(1000);
        entry.BalanceAfter.Should().Be(900);
    }

    [Fact]
    public void Debit_WhenInsufficientBalance_Throws()
    {
        var wallet = Wallet.Create(Guid.NewGuid());

        var act = () => wallet.Debit(100, LedgerEventType.SpinBet);

        act.Should().Throw<DomainException>()
            .Which.Code.Should().Be("INSUFFICIENT_BALANCE");
    }

    [Fact]
    public void Debit_ZeroOrNegativeAmount_Throws()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff();

        var act = () => wallet.Debit(0, LedgerEventType.SpinBet);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Credit_IncreasesBalance()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff();

        var entry = wallet.Credit(500, LedgerEventType.SpinWin);

        wallet.CurrentBalance.Should().Be(1500);
        entry.Amount.Should().Be(500);
        entry.BalanceBefore.Should().Be(1000);
        entry.BalanceAfter.Should().Be(1500);
    }

    [Fact]
    public void Credit_ZeroOrNegativeAmount_Throws()
    {
        var wallet = Wallet.Create(Guid.NewGuid());

        var act = () => wallet.Credit(-100, LedgerEventType.SpinWin);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void BalanceNeverGoesNegative()
    {
        var wallet = Wallet.Create(Guid.NewGuid());
        wallet.TopOff(); // 1000 credits

        // Debit exact balance should work
        wallet.Debit(1000, LedgerEventType.SpinBet);
        wallet.CurrentBalance.Should().Be(0);

        // Any further debit should fail
        var act = () => wallet.Debit(1, LedgerEventType.SpinBet);
        act.Should().Throw<DomainException>();
    }
}
