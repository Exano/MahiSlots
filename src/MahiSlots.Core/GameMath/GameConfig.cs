using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

/// <summary>
/// Versioned game configuration: symbol weights, paytable, reel strips.
/// </summary>
public sealed record GameConfig
{
    public required string Version { get; init; }

    /// <summary>Reel strips: one array of symbols per reel (5 reels).</summary>
    public required SymbolType[][] ReelStrips { get; init; }

    /// <summary>Paytable: symbol → count → payout multiplier (for payline wins).</summary>
    public required Dictionary<SymbolType, Dictionary<int, long>> Paytable { get; init; }

    /// <summary>Scatter paytable: count → payout multiplier.</summary>
    public required Dictionary<int, long> ScatterPaytable { get; init; }

    /// <summary>Free spins awarded per scatter count: count → free spins.</summary>
    public required Dictionary<int, int> FreeSpinTriggers { get; init; }

    public static GameConfig CreateDefault()
    {
        var reelStrip = new[]
        {
            SymbolType.J, SymbolType.J, SymbolType.J,
            SymbolType.Q, SymbolType.Q, SymbolType.Q,
            SymbolType.K, SymbolType.K, SymbolType.K,
            SymbolType.A, SymbolType.A, SymbolType.A,
            SymbolType.Premium1, SymbolType.Premium1,
            SymbolType.Premium2, SymbolType.Premium2,
            SymbolType.Premium3, SymbolType.Premium3,
            SymbolType.Premium4,
            SymbolType.Wild,
            SymbolType.Scatter,
        };

        return new GameConfig
        {
            Version = "v1.0.0",
            ReelStrips = Enumerable.Range(0, 5).Select(_ => reelStrip.ToArray()).ToArray(),
            Paytable = new Dictionary<SymbolType, Dictionary<int, long>>
            {
                [SymbolType.J] = new() { [3] = 5, [4] = 15, [5] = 50 },
                [SymbolType.Q] = new() { [3] = 5, [4] = 15, [5] = 50 },
                [SymbolType.K] = new() { [3] = 10, [4] = 25, [5] = 75 },
                [SymbolType.A] = new() { [3] = 10, [4] = 25, [5] = 75 },
                [SymbolType.Premium1] = new() { [3] = 20, [4] = 50, [5] = 150 },
                [SymbolType.Premium2] = new() { [3] = 25, [4] = 75, [5] = 200 },
                [SymbolType.Premium3] = new() { [3] = 40, [4] = 100, [5] = 300 },
                [SymbolType.Premium4] = new() { [3] = 50, [4] = 150, [5] = 500 },
            },
            ScatterPaytable = new Dictionary<int, long>
            {
                [3] = 5,
                [4] = 20,
                [5] = 100,
            },
            FreeSpinTriggers = new Dictionary<int, int>
            {
                [3] = 8,
                [4] = 12,
                [5] = 20,
            }
        };
    }
}
