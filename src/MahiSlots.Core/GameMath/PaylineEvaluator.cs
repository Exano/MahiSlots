using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

/// <summary>
/// Evaluates payline wins using left-to-right matching with wild substitution.
/// Wild substitutes for all paying symbols except Scatter.
/// </summary>
public static class PaylineEvaluator
{
    public static IReadOnlyList<PaylineResult> Evaluate(SymbolType[][] grid, GameConfig config, long wagerPerLine)
    {
        var results = new List<PaylineResult>();

        for (int i = 0; i < PaylineDefinitions.PaylineCount; i++)
        {
            var payline = PaylineDefinitions.Paylines[i];
            var result = EvaluateSinglePayline(grid, payline, config, wagerPerLine, i + 1);
            if (result is not null)
                results.Add(result);
        }

        return results;
    }

    private static PaylineResult? EvaluateSinglePayline(
        SymbolType[][] grid, int[] payline, GameConfig config, long wagerPerLine, int lineNumber)
    {
        // Get symbols along the payline
        var symbols = new SymbolType[PaylineDefinitions.ReelCount];
        for (int reel = 0; reel < PaylineDefinitions.ReelCount; reel++)
            symbols[reel] = grid[reel][payline[reel]];

        // Determine the matching symbol (first non-wild from left)
        SymbolType? matchSymbol = null;
        for (int reel = 0; reel < PaylineDefinitions.ReelCount; reel++)
        {
            if (symbols[reel] != SymbolType.Wild)
            {
                matchSymbol = symbols[reel];
                break;
            }
        }

        // All wilds — treat as the highest paying symbol
        if (matchSymbol is null)
            matchSymbol = SymbolType.Premium4;

        // Scatter doesn't pay on paylines
        if (matchSymbol == SymbolType.Scatter)
            return null;

        // Count consecutive matching symbols from left (wild counts)
        int matchCount = 0;
        for (int reel = 0; reel < PaylineDefinitions.ReelCount; reel++)
        {
            if (symbols[reel] == matchSymbol.Value || symbols[reel] == SymbolType.Wild)
                matchCount++;
            else
                break;
        }

        // Look up payout
        if (!config.Paytable.TryGetValue(matchSymbol.Value, out var symbolPayouts))
            return null;

        if (!symbolPayouts.TryGetValue(matchCount, out var multiplier))
            return null;

        var amount = multiplier * wagerPerLine;
        var positions = new int[matchCount][];
        for (int reel = 0; reel < matchCount; reel++)
            positions[reel] = new[] { reel, payline[reel] };

        return new PaylineResult(lineNumber, amount, positions, matchSymbol.Value, matchCount);
    }
}
