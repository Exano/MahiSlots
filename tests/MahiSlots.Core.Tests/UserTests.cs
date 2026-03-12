using FluentAssertions;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Enums;

namespace MahiSlots.Core.Tests;

public sealed class UserTests
{
    [Fact]
    public void Create_SetsDisplayNameAndPlayerRole()
    {
        var user = User.Create("Test User");

        user.DisplayName.Should().Be("Test User");
        user.Role.Should().Be(UserRole.Player);
        user.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_Throws()
    {
        var act = () => User.Create("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithWhitespaceName_Throws()
    {
        var act = () => User.Create("   ");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void PromoteToAdmin_ChangesRole()
    {
        var user = User.Create("Admin User");

        user.PromoteToAdmin();

        user.Role.Should().Be(UserRole.Admin);
    }
}
