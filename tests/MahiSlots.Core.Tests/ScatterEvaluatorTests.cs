using FluentAssertions;
using MahiSlots.Core.Enums;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class ScatterEvaluatorTests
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

    [Fact]
    public void TwoScatters_NoResult()
    {
        var grid = MakeGrid(SymbolType.J);
        grid[0][0] = SymbolType.Scatter;
        grid[2][1] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 100);

        result.Should().BeNull();
    }

    [Fact]
    public void ThreeScatters_Awards8FreeSpins()
    {
        var grid = MakeGrid(SymbolType.J);
        grid[0][0] = SymbolType.Scatter;
        grid[2][1] = SymbolType.Scatter;
        grid[4][3] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 100);

        result.Should().NotBeNull();
        result!.ScatterCount.Should().Be(3);
        result.FreeSpinsAwarded.Should().Be(8);
        result.PayoutAmount.Should().Be(500); // 5 × 100
    }

    [Fact]
    public void FourScatters_Awards12FreeSpins()
    {
        var grid = MakeGrid(SymbolType.J);
        grid[0][0] = SymbolType.Scatter;
        grid[1][2] = SymbolType.Scatter;
        grid[3][1] = SymbolType.Scatter;
        grid[4][3] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 100);

        result.Should().NotBeNull();
        result!.ScatterCount.Should().Be(4);
        result.FreeSpinsAwarded.Should().Be(12);
        result.PayoutAmount.Should().Be(2000); // 20 × 100
    }

    [Fact]
    public void FiveScatters_Awards20FreeSpins()
    {
        var grid = MakeGrid(SymbolType.J);
        grid[0][0] = SymbolType.Scatter;
        grid[1][1] = SymbolType.Scatter;
        grid[2][2] = SymbolType.Scatter;
        grid[3][3] = SymbolType.Scatter;
        grid[4][0] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 100);

        result.Should().NotBeNull();
        result!.ScatterCount.Should().Be(5);
        result.FreeSpinsAwarded.Should().Be(20);
        result.PayoutAmount.Should().Be(10000); // 100 × 100
    }

    [Fact]
    public void ScatterPositions_AreRecorded()
    {
        var grid = MakeGrid(SymbolType.J);
        grid[0][0] = SymbolType.Scatter;
        grid[2][1] = SymbolType.Scatter;
        grid[4][3] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 100);

        result!.Positions.Length.Should().Be(3);
        result.Positions.Should().ContainEquivalentOf(new[] { 0, 0 });
        result.Positions.Should().ContainEquivalentOf(new[] { 2, 1 });
        result.Positions.Should().ContainEquivalentOf(new[] { 4, 3 });
    }

    [Fact]
    public void ScatterCountAnywhere_NotJustPaylines()
    {
        // Scatters in various positions that don't align to any payline
        var grid = MakeGrid(SymbolType.J);
        grid[0][3] = SymbolType.Scatter;
        grid[1][0] = SymbolType.Scatter;
        grid[2][2] = SymbolType.Scatter;

        var result = ScatterEvaluator.Evaluate(grid, _config, totalWager: 50);

        result.Should().NotBeNull();
        result!.ScatterCount.Should().Be(3);
    }
}
