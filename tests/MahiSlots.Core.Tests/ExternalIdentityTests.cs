using FluentAssertions;
using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Tests;

public sealed class ExternalIdentityTests
{
    [Fact]
    public void Create_WithValidData_Succeeds()
    {
        var userId = Guid.NewGuid();
        var identity = ExternalIdentity.Create(userId, "google", "12345");

        identity.UserId.Should().Be(userId);
        identity.Provider.Should().Be("google");
        identity.ProviderSubject.Should().Be("12345");
    }

    [Fact]
    public void Create_WithEmptyProvider_Throws()
    {
        var act = () => ExternalIdentity.Create(Guid.NewGuid(), "", "12345");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptySubject_Throws()
    {
        var act = () => ExternalIdentity.Create(Guid.NewGuid(), "google", "");

        act.Should().Throw<ArgumentException>();
    }
}
