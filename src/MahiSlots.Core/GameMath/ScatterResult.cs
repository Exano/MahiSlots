namespace MahiSlots.Core.GameMath;

public sealed record ScatterResult(
    int ScatterCount,
    long PayoutAmount,
    int FreeSpinsAwarded,
    int[][] Positions);
