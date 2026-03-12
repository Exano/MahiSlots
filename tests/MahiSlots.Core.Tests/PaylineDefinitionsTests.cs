using FluentAssertions;
using MahiSlots.Core.GameMath;

namespace MahiSlots.Core.Tests;

public sealed class PaylineDefinitionsTests
{
    [Fact]
    public void Has25Paylines()
    {
        PaylineDefinitions.Paylines.Length.Should().Be(25);
    }

    [Fact]
    public void EachPaylineHas5Positions()
    {
        foreach (var payline in PaylineDefinitions.Paylines)
            payline.Length.Should().Be(5);
    }

    [Fact]
    public void AllRowIndicesAreInRange()
    {
        foreach (var payline in PaylineDefinitions.Paylines)
        {
            foreach (var row in payline)
            {
                row.Should().BeGreaterThanOrEqualTo(0);
                row.Should().BeLessThan(PaylineDefinitions.RowCount);
            }
        }
    }

    [Fact]
    public void StraightPaylines_AreCorrect()
    {
        // Lines 1-4 are straight across each row
        PaylineDefinitions.Paylines[0].Should().BeEquivalentTo(new[] { 0, 0, 0, 0, 0 });
        PaylineDefinitions.Paylines[1].Should().BeEquivalentTo(new[] { 1, 1, 1, 1, 1 });
        PaylineDefinitions.Paylines[2].Should().BeEquivalentTo(new[] { 2, 2, 2, 2, 2 });
        PaylineDefinitions.Paylines[3].Should().BeEquivalentTo(new[] { 3, 3, 3, 3, 3 });
    }

    [Fact]
    public void VShapePayline_IsCorrect()
    {
        PaylineDefinitions.Paylines[4].Should().BeEquivalentTo(new[] { 0, 1, 2, 1, 0 });
    }
}
