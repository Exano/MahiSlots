using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

/// <summary>
/// Orchestrates grid generation → payline evaluation → scatter evaluation → combined outcome.
/// </summary>
public static class OutcomeResolver
{
    public static SpinOutcome Resolve(GameConfig config, long wagerAmount, Random rng)
    {
        var grid = ReelResolver.Resolve(config, rng);
        long wagerPerLine = wagerAmount / PaylineDefinitions.PaylineCount;

        var paylineResults = PaylineEvaluator.Evaluate(grid, config, wagerPerLine);
        var scatterResult = ScatterEvaluator.Evaluate(grid, config, wagerAmount);

        long totalWin = 0;
        foreach (var pl in paylineResults)
            totalWin += pl.Amount;

        if (scatterResult is not null)
            totalWin += scatterResult.PayoutAmount;

        return new SpinOutcome(
            grid,
            paylineResults,
            scatterResult,
            totalWin,
            scatterResult?.FreeSpinsAwarded ?? 0,
            config.Version);
    }
}
