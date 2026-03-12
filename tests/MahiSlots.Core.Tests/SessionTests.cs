using FluentAssertions;
using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Tests;

public sealed class SessionTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var userId = Guid.NewGuid();
        var session = Session.Create(userId, TimeSpan.FromHours(24));

        session.UserId.Should().Be(userId);
        session.RevokedAt.Should().BeNull();
        session.ExpiresAt.Should().BeAfter(session.IssuedAt);
    }

    [Fact]
    public void IsValid_WhenNotRevokedAndNotExpired_ReturnsTrue()
    {
        var session = Session.Create(Guid.NewGuid(), TimeSpan.FromHours(24));

        session.IsValid().Should().BeTrue();
    }

    [Fact]
    public void IsValid_WhenRevoked_ReturnsFalse()
    {
        var session = Session.Create(Guid.NewGuid(), TimeSpan.FromHours(24));
        session.Revoke();

        session.IsValid().Should().BeFalse();
    }

    [Fact]
    public void Revoke_SetsRevokedAt()
    {
        var session = Session.Create(Guid.NewGuid(), TimeSpan.FromHours(24));
        session.Revoke();

        session.RevokedAt.Should().NotBeNull();
    }

    [Fact]
    public void Revoke_WhenAlreadyRevoked_IsIdempotent()
    {
        var session = Session.Create(Guid.NewGuid(), TimeSpan.FromHours(24));
        session.Revoke();
        var firstRevokedAt = session.RevokedAt;

        session.Revoke();

        session.RevokedAt.Should().Be(firstRevokedAt);
    }
}
