using MahiSlots.Core.Enums;

namespace MahiSlots.Core.GameMath;

public sealed record PaylineResult(
    int LineNumber,
    long Amount,
    int[][] Positions,
    SymbolType Symbol,
    int MatchCount);
