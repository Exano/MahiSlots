using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

public sealed record SpinOutcome(
    SymbolType[][] Grid,
    IReadOnlyList<PaylineResult> WinningPaylines,
    ScatterResult? ScatterResult,
    long TotalWinAmount,
    int FreeSpinsAwarded,
    string GameConfigVersion);
