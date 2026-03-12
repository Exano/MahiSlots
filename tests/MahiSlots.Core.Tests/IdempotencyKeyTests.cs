using FluentAssertions;
using MahiSlots.Core.ValueObjects;

namespace MahiSlots.Core.Tests;

public sealed class IdempotencyKeyTests
{
    [Fact]
    public void Create_WithValidValue_Succeeds()
    {
        var key = new IdempotencyKey("test-key-123");

        key.Value.Should().Be("test-key-123");
    }

    [Fact]
    public void Create_WithEmptyValue_Throws()
    {
        var act = () => new IdempotencyKey("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void EqualKeys_AreEqual()
    {
        var key1 = new IdempotencyKey("same-key");
        var key2 = new IdempotencyKey("same-key");

        key1.Should().Be(key2);
    }

    [Fact]
    public void DifferentKeys_AreNotEqual()
    {
        var key1 = new IdempotencyKey("key-1");
        var key2 = new IdempotencyKey("key-2");

        key1.Should().NotBe(key2);
    }
}
