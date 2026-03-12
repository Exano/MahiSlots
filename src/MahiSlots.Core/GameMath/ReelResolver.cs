using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

/// <summary>
/// Generates a 5x4 grid from reel strips using an RNG.
/// Grid[reelIndex][rowIndex] = symbol at that position.
/// </summary>
public static class ReelResolver
{
    public static SymbolType[][] Resolve(GameConfig config, Random rng)
    {
        var grid = new SymbolType[PaylineDefinitions.ReelCount][];

        for (int reel = 0; reel < PaylineDefinitions.ReelCount; reel++)
        {
            var strip = config.ReelStrips[reel];
            var startPos = rng.Next(strip.Length);

            grid[reel] = new SymbolType[PaylineDefinitions.RowCount];
            for (int row = 0; row < PaylineDefinitions.RowCount; row++)
            {
                grid[reel][row] = strip[(startPos + row) % strip.Length];
            }
        }

        return grid;
    }
}
