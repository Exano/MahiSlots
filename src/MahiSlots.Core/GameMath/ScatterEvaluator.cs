using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

/// <summary>
/// Evaluates scatter pays and free spin triggers.
/// Scatters are counted anywhere on the grid, independent of paylines.
/// </summary>
public static class ScatterEvaluator
{
    public static ScatterResult? Evaluate(SymbolType[][] grid, GameConfig config, long totalWager)
    {
        var positions = new List<int[]>();

        for (int reel = 0; reel < PaylineDefinitions.ReelCount; reel++)
        {
            for (int row = 0; row < PaylineDefinitions.RowCount; row++)
            {
                if (grid[reel][row] == SymbolType.Scatter)
                    positions.Add(new[] { reel, row });
            }
        }

        int count = positions.Count;
        if (count < 3)
            return null;

        config.ScatterPaytable.TryGetValue(count, out var multiplier);
        config.FreeSpinTriggers.TryGetValue(count, out var freeSpins);

        // For 5+ scatters, use the highest defined tier
        if (count > 5)
        {
            if (config.ScatterPaytable.TryGetValue(5, out var max5))
                multiplier = max5;
            if (config.FreeSpinTriggers.TryGetValue(5, out var maxFs))
                freeSpins = maxFs;
        }

        return new ScatterResult(
            count,
            multiplier * totalWager,
            freeSpins,
            positions.ToArray());
    }
}
