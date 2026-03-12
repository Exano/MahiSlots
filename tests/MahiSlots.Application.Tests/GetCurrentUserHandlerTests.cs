using FluentAssertions;
using MahiSlots.Application.Users;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using NSubstitute;
using CoreWallet = MahiSlots.Core.Entities.Wallet;

namespace MahiSlots.Application.Tests;

public sealed class GetCurrentUserHandlerTests
{
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IWalletRepository _walletRepo = Substitute.For<IWalletRepository>();
    private readonly GetCurrentUserHandler _handler;

    public GetCurrentUserHandlerTests()
    {
        _handler = new GetCurrentUserHandler(_userRepo, _walletRepo);
    }

    [Fact]
    public async Task Handle_ReturnsUserWithWalletInfo()
    {
        var user = User.Create("Test User");
        var wallet = CoreWallet.Create(user.Id);
        wallet.TopOff();

        _userRepo.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _walletRepo.GetByUserIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(wallet);

        var result = await _handler.Handle(
            new GetCurrentUserQuery(user.Id), CancellationToken.None);

        result.UserId.Should().Be(user.Id);
        result.DisplayName.Should().Be("Test User");
        result.WalletBalance.Should().Be(1000);
        result.CanTopOff.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_Throws()
    {
        _userRepo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((User?)null);

        var act = () => _handler.Handle(
            new GetCurrentUserQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_NewWallet_ShowsCanTopOff()
    {
        var user = User.Create("New User");
        var wallet = CoreWallet.Create(user.Id);

        _userRepo.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _walletRepo.GetByUserIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(wallet);

        var result = await _handler.Handle(
            new GetCurrentUserQuery(user.Id), CancellationToken.None);

        result.WalletBalance.Should().Be(0);
        result.CanTopOff.Should().BeTrue();
    }
}
