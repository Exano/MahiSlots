namespace MahiSlots.Core.GameMath;

public static class PaylineDefinitions
{
    public const int ReelCount = 5;
    public const int RowCount = 4;
    public const int PaylineCount = 25;

    /// <summary>
    /// 25 fixed paylines for a 5x4 grid. Each payline is an array of 5 row indices (one per reel).
    /// Rows are zero-indexed from top (0) to bottom (3).
    /// </summary>
    public static readonly int[][] Paylines = new[]
    {
        new[] { 0, 0, 0, 0, 0 }, // Line 1
        new[] { 1, 1, 1, 1, 1 }, // Line 2
        new[] { 2, 2, 2, 2, 2 }, // Line 3
        new[] { 3, 3, 3, 3, 3 }, // Line 4
        new[] { 0, 1, 2, 1, 0 }, // Line 5
        new[] { 3, 2, 1, 2, 3 }, // Line 6
        new[] { 1, 0, 0, 0, 1 }, // Line 7
        new[] { 2, 3, 3, 3, 2 }, // Line 8
        new[] { 0, 1, 1, 1, 0 }, // Line 9
        new[] { 3, 2, 2, 2, 3 }, // Line 10
        new[] { 1, 2, 3, 2, 1 }, // Line 11
        new[] { 2, 1, 0, 1, 2 }, // Line 12
        new[] { 0, 0, 1, 0, 0 }, // Line 13
        new[] { 3, 3, 2, 3, 3 }, // Line 14
        new[] { 1, 1, 2, 1, 1 }, // Line 15
        new[] { 2, 2, 1, 2, 2 }, // Line 16
        new[] { 0, 1, 0, 1, 0 }, // Line 17
        new[] { 3, 2, 3, 2, 3 }, // Line 18
        new[] { 1, 0, 1, 0, 1 }, // Line 19
        new[] { 2, 3, 2, 3, 2 }, // Line 20
        new[] { 0, 2, 3, 2, 0 }, // Line 21
        new[] { 3, 1, 0, 1, 3 }, // Line 22
        new[] { 1, 3, 2, 3, 1 }, // Line 23
        new[] { 2, 0, 1, 0, 2 }, // Line 24
        new[] { 0, 2, 1, 2, 0 }, // Line 25
    };
}
