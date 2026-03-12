using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;
using MahiSlots.Core.Exceptions;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class SpinTests
{
    [Fact]
    public void Create_SetsPendingStatus()
    {
        var spin = Spin.Create(Guid.NewGuid(), "machine-1", 100, "key-1");

        spin.Status.Should().Be(SpinStatus.Pending);
        spin.WagerAmount.Should().Be(100);
    }

    [Fact]
    public void Create_WithZeroWager_Throws()
    {
        var act = () => Spin.Create(Guid.NewGuid(), "machine-1", 0, "key-1");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithNegativeWager_Throws()
    {
        var act = () => Spin.Create(Guid.NewGuid(), "machine-1", -50, "key-1");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptyMachineId_Throws()
    {
        var act = () => Spin.Create(Guid.NewGuid(), "", 100, "key-1");

        act.Should().Throw<ArgumentException>();
    }

    // State: PENDING → WAGER_POSTED
    [Fact]
    public void PostWager_FromPending_Succeeds()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");

        spin.PostWager();

        spin.Status.Should().Be(SpinStatus.WagerPosted);
    }

    // State: WAGER_POSTED → RESOLVED_WIN
    [Fact]
    public void Resolve_WithWin_SetsResolvedWin()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();

        var outcome = new SpinOutcome(
            new SymbolType[5][], Array.Empty<PaylineResult>(), null,
            TotalWinAmount: 200, FreeSpinsAwarded: 0, GameConfigVersion: "v1.0.0");

        spin.Resolve(outcome);

        spin.Status.Should().Be(SpinStatus.ResolvedWin);
        spin.TotalWinAmount.Should().Be(200);
        spin.GameConfigVersion.Should().Be("v1.0.0");
    }

    // State: WAGER_POSTED → RESOLVED_LOSS
    [Fact]
    public void Resolve_WithNoWin_SetsResolvedLoss()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();

        var outcome = new SpinOutcome(
            new SymbolType[5][], Array.Empty<PaylineResult>(), null,
            TotalWinAmount: 0, FreeSpinsAwarded: 0, GameConfigVersion: "v1.0.0");

        spin.Resolve(outcome);

        spin.Status.Should().Be(SpinStatus.ResolvedLoss);
    }

    // State: PENDING → FAILED
    [Fact]
    public void MarkFailed_FromPending_Succeeds()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");

        spin.MarkFailed();

        spin.Status.Should().Be(SpinStatus.Failed);
    }

    // State: WAGER_POSTED → FAILED
    [Fact]
    public void MarkFailed_FromWagerPosted_Succeeds()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();

        spin.MarkFailed();

        spin.Status.Should().Be(SpinStatus.Failed);
    }

    // State: FAILED → REFUNDED
    [Fact]
    public void MarkRefunded_FromFailed_Succeeds()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();
        spin.MarkFailed();

        spin.MarkRefunded();

        spin.Status.Should().Be(SpinStatus.Refunded);
    }

    // Invalid transitions
    [Fact]
    public void PostWager_FromWagerPosted_Throws()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();

        var act = () => spin.PostWager();

        act.Should().Throw<DomainException>().Which.Code.Should().Be("INVALID_STATE");
    }

    [Fact]
    public void Resolve_FromPending_Throws()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");

        var outcome = new SpinOutcome(
            new SymbolType[5][], Array.Empty<PaylineResult>(), null, 0, 0, "v1");

        var act = () => spin.Resolve(outcome);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("INVALID_STATE");
    }

    [Fact]
    public void MarkFailed_FromResolved_Throws()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();
        spin.Resolve(new SpinOutcome(
            new SymbolType[5][], Array.Empty<PaylineResult>(), null, 0, 0, "v1"));

        var act = () => spin.MarkFailed();

        act.Should().Throw<DomainException>().Which.Code.Should().Be("INVALID_STATE");
    }

    [Fact]
    public void MarkRefunded_FromPending_Throws()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");

        var act = () => spin.MarkRefunded();

        act.Should().Throw<DomainException>().Which.Code.Should().Be("INVALID_STATE");
    }

    [Fact]
    public void Resolve_WithFreeSpins_SetsAwarded()
    {
        var spin = Spin.Create(Guid.NewGuid(), "m", 100, "k");
        spin.PostWager();

        var outcome = new SpinOutcome(
            new SymbolType[5][], Array.Empty<PaylineResult>(),
            new ScatterResult(3, 500, 8, Array.Empty<int[]>()),
            TotalWinAmount: 500, FreeSpinsAwarded: 8, GameConfigVersion: "v1");

        spin.Resolve(outcome);

        spin.FreeSpinsAwarded.Should().Be(8);
        spin.RemainingFreeSpins.Should().Be(8);
    }
}
