using FluentAssertions;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class ReelResolverTests
{
    private readonly GameConfig _config = GameConfig.CreateDefault();

    [Fact]
    public void Resolve_Returns5ReelsWith4RowsEach()
    {
        var rng = new Random(42);
        var grid = ReelResolver.Resolve(_config, rng);

        grid.Length.Should().Be(5);
        foreach (var reel in grid)
            reel.Length.Should().Be(4);
    }

    [Fact]
    public void Resolve_IsDeterministicWithSameSeed()
    {
        var grid1 = ReelResolver.Resolve(_config, new Random(123));
        var grid2 = ReelResolver.Resolve(_config, new Random(123));

        for (int reel = 0; reel < 5; reel++)
            grid1[reel].Should().BeEquivalentTo(grid2[reel]);
    }

    [Fact]
    public void Resolve_DifferentSeedsProduceDifferentGrids()
    {
        var grid1 = ReelResolver.Resolve(_config, new Random(1));
        var grid2 = ReelResolver.Resolve(_config, new Random(999));

        // At least one position should differ
        bool anyDiff = false;
        for (int reel = 0; reel < 5 && !anyDiff; reel++)
            for (int row = 0; row < 4 && !anyDiff; row++)
                if (grid1[reel][row] != grid2[reel][row])
                    anyDiff = true;

        anyDiff.Should().BeTrue();
    }

    [Fact]
    public void Resolve_SymbolsComFromReelStrips()
    {
        var rng = new Random(42);
        var grid = ReelResolver.Resolve(_config, rng);

        for (int reel = 0; reel < 5; reel++)
        {
            foreach (var symbol in grid[reel])
            {
                _config.ReelStrips[reel].Should().Contain(symbol);
            }
        }
    }
}
