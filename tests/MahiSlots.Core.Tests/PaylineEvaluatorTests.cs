using FluentAssertions;
using MahiSlots.Core.Enums;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class PaylineEvaluatorTests
{
    private readonly GameConfig _config = GameConfig.CreateDefault();

    private static SymbolType[][] MakeGrid(SymbolType fill)
    {
        var grid = new SymbolType[5][];
        for (int r = 0; r < 5; r++)
        {
            grid[r] = new SymbolType[4];
            for (int row = 0; row < 4; row++)
                grid[r][row] = fill;
        }
        return grid;
    }

    private static SymbolType[][] MakeGridWithRow(int rowIndex, SymbolType[] symbols)
    {
        var grid = MakeGrid(SymbolType.J); // fill with non-matching symbol
        for (int reel = 0; reel < 5; reel++)
            grid[reel][rowIndex] = symbols[reel];
        return grid;
    }

    [Fact]
    public void AllJs_OnPayline1_Pays5OfAKind()
    {
        var grid = MakeGrid(SymbolType.J);
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        // Payline 1 is all row 0 — should get 5 J matches
        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(50); // J × 5 = 50 multiplier × 1 wager
        line1.Symbol.Should().Be(SymbolType.J);
        line1.MatchCount.Should().Be(5);
    }

    [Fact]
    public void ThreeMatchingSymbols_FromLeft_Pays()
    {
        // Row 0: K K K J J
        var grid = MakeGridWithRow(0, new[] { SymbolType.K, SymbolType.K, SymbolType.K, SymbolType.J, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 2);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(20); // K × 3 = 10 multiplier × 2 wager
        line1.Symbol.Should().Be(SymbolType.K);
        line1.MatchCount.Should().Be(3);
    }

    [Fact]
    public void WildSubstitutes_ForPayingSymbol()
    {
        // Row 0: A Wild A J J — Wild extends the A match to 3
        var grid = MakeGridWithRow(0, new[] { SymbolType.A, SymbolType.Wild, SymbolType.A, SymbolType.J, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(10); // A × 3 = 10
        line1.Symbol.Should().Be(SymbolType.A);
        line1.MatchCount.Should().Be(3);
    }

    [Fact]
    public void WildAtStart_MatchesNextNonWild()
    {
        // Row 0: Wild Premium4 Premium4 J J — Wild adopts Premium4
        var grid = MakeGridWithRow(0, new[] { SymbolType.Wild, SymbolType.Premium4, SymbolType.Premium4, SymbolType.J, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(50); // Premium4 × 3 = 50
        line1.Symbol.Should().Be(SymbolType.Premium4);
        line1.MatchCount.Should().Be(3);
    }

    [Fact]
    public void AllWilds_TreatedAsHighestSymbol()
    {
        var grid = MakeGrid(SymbolType.Wild);
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(500); // Premium4 × 5 = 500
        line1.Symbol.Should().Be(SymbolType.Premium4);
        line1.MatchCount.Should().Be(5);
    }

    [Fact]
    public void WildDoesNotSubstitute_ForScatter()
    {
        // Row 0: Scatter Wild Wild Wild Wild
        var grid = MakeGridWithRow(0, new[] { SymbolType.Scatter, SymbolType.Wild, SymbolType.Wild, SymbolType.Wild, SymbolType.Wild });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().BeNull(); // Scatter doesn't pay on paylines
    }

    [Fact]
    public void TwoMatchingSymbols_DoesNotPay()
    {
        // Row 0: K K J J J
        var grid = MakeGridWithRow(0, new[] { SymbolType.K, SymbolType.K, SymbolType.J, SymbolType.J, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        // Line 1 (all row 0): K K then break, only 2 Ks — no payout
        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().BeNull();
    }

    [Fact]
    public void Premium4_FiveOfAKind_PaysHighest()
    {
        var grid = MakeGrid(SymbolType.Premium4);
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 10);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(5000); // 500 × 10
        line1.Symbol.Should().Be(SymbolType.Premium4);
        line1.MatchCount.Should().Be(5);
    }

    [Fact]
    public void MultiplePaylines_CanWinSimultaneously()
    {
        // Fill entire grid with A's — all 25 paylines should win
        var grid = MakeGrid(SymbolType.A);
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        results.Count.Should().Be(25); // All paylines
        results.Should().AllSatisfy(r => r.Amount.Should().Be(75)); // A × 5 = 75
    }

    [Fact]
    public void WinningPositions_AreCorrect()
    {
        // Row 0: K K K J J — 3-match on payline 1
        var grid = MakeGridWithRow(0, new[] { SymbolType.K, SymbolType.K, SymbolType.K, SymbolType.J, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.First(r => r.LineNumber == 1);
        line1.Positions.Length.Should().Be(3);
        line1.Positions[0].Should().BeEquivalentTo(new[] { 0, 0 }); // reel 0, row 0
        line1.Positions[1].Should().BeEquivalentTo(new[] { 1, 0 });
        line1.Positions[2].Should().BeEquivalentTo(new[] { 2, 0 });
    }

    [Fact]
    public void FourOfAKind_PaysCorrectly()
    {
        // Row 0: Q Q Q Q J
        var grid = MakeGridWithRow(0, new[] { SymbolType.Q, SymbolType.Q, SymbolType.Q, SymbolType.Q, SymbolType.J });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().NotBeNull();
        line1!.Amount.Should().Be(15); // Q × 4 = 15
        line1.Symbol.Should().Be(SymbolType.Q);
        line1.MatchCount.Should().Be(4);
    }

    [Fact]
    public void NonConsecutiveMatch_DoesNotCount()
    {
        // Row 0: K J K K K — break at position 1, only 1 K from left
        var grid = MakeGridWithRow(0, new[] { SymbolType.K, SymbolType.J, SymbolType.K, SymbolType.K, SymbolType.K });
        var results = PaylineEvaluator.Evaluate(grid, _config, wagerPerLine: 1);

        var line1 = results.FirstOrDefault(r => r.LineNumber == 1);
        line1.Should().BeNull(); // Only 1 consecutive K — no payout
    }
}
