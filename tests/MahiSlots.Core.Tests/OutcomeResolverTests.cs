using FluentAssertions;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class OutcomeResolverTests
{
    private readonly GameConfig _config = GameConfig.CreateDefault();

    [Fact]
    public void Resolve_ReturnsDeterministicOutcome()
    {
        var outcome1 = OutcomeResolver.Resolve(_config, 100, new Random(42));
        var outcome2 = OutcomeResolver.Resolve(_config, 100, new Random(42));

        outcome1.TotalWinAmount.Should().Be(outcome2.TotalWinAmount);
        outcome1.FreeSpinsAwarded.Should().Be(outcome2.FreeSpinsAwarded);
        outcome1.GameConfigVersion.Should().Be("v1.0.0");
    }

    [Fact]
    public void Resolve_GridIs5x4()
    {
        var outcome = OutcomeResolver.Resolve(_config, 100, new Random(42));

        outcome.Grid.Length.Should().Be(5);
        foreach (var reel in outcome.Grid)
            reel.Length.Should().Be(4);
    }

    [Fact]
    public void Resolve_TotalWinIsNonNegative()
    {
        // Run many spins — total win should never be negative
        for (int seed = 0; seed < 100; seed++)
        {
            var outcome = OutcomeResolver.Resolve(_config, 100, new Random(seed));
            outcome.TotalWinAmount.Should().BeGreaterThanOrEqualTo(0);
        }
    }

    [Fact]
    public void Resolve_TotalWinEqualsSumOfPaylineAndScatterWins()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var outcome = OutcomeResolver.Resolve(_config, 100, new Random(seed));

            long paylineTotal = outcome.WinningPaylines.Sum(p => p.Amount);
            long scatterTotal = outcome.ScatterResult?.PayoutAmount ?? 0;

            outcome.TotalWinAmount.Should().Be(paylineTotal + scatterTotal);
        }
    }

    [Fact]
    public void Resolve_RecordsConfigVersion()
    {
        var outcome = OutcomeResolver.Resolve(_config, 100, new Random(42));

        outcome.GameConfigVersion.Should().Be("v1.0.0");
    }
}
