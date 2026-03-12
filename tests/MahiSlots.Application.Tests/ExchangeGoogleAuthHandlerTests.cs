using FluentAssertions;
using MahiSlots.Application.Auth;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using NSubstitute;
using CoreWallet = MahiSlots.Core.Entities.Wallet;

namespace MahiSlots.Application.Tests;

public sealed class ExchangeGoogleAuthHandlerTests
{
    private readonly IAuthService _authService = Substitute.For<IAuthService>();
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IWalletRepository _walletRepo = Substitute.For<IWalletRepository>();
    private readonly ISessionRepository _sessionRepo = Substitute.For<ISessionRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ExchangeGoogleAuthHandler _handler;

    public ExchangeGoogleAuthHandlerTests()
    {
        _handler = new ExchangeGoogleAuthHandler(_authService, _userRepo, _walletRepo, _sessionRepo, _unitOfWork);
    }

    [Fact]
    public async Task Handle_NewUser_CreatesUserWalletAndSession()
    {
        _authService.ExchangeGoogleCodeAsync("token", Arg.Any<CancellationToken>())
            .Returns(new GoogleUserInfo("sub-123", "test@example.com", "Test User"));
        _userRepo.GetByExternalIdentityAsync("google", "sub-123", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var result = await _handler.Handle(
            new ExchangeGoogleAuthCommand("token"), CancellationToken.None);

        result.DisplayName.Should().Be("Test User");
        result.SessionId.Should().NotBeEmpty();
        await _userRepo.Received(1).AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _userRepo.Received(1).AddExternalIdentityAsync(Arg.Any<ExternalIdentity>(), Arg.Any<CancellationToken>());
        await _walletRepo.Received(1).AddAsync(Arg.Any<CoreWallet>(), Arg.Any<CancellationToken>());
        await _sessionRepo.Received(1).AddAsync(Arg.Any<Session>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ExistingUser_CreatesSessionOnly()
    {
        var existingUser = User.Create("Existing User");
        _authService.ExchangeGoogleCodeAsync("token", Arg.Any<CancellationToken>())
            .Returns(new GoogleUserInfo("sub-123", "test@example.com", "Existing User"));
        _userRepo.GetByExternalIdentityAsync("google", "sub-123", Arg.Any<CancellationToken>())
            .Returns(existingUser);

        var result = await _handler.Handle(
            new ExchangeGoogleAuthCommand("token"), CancellationToken.None);

        result.UserId.Should().Be(existingUser.Id);
        await _userRepo.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _walletRepo.DidNotReceive().AddAsync(Arg.Any<CoreWallet>(), Arg.Any<CancellationToken>());
        await _sessionRepo.Received(1).AddAsync(Arg.Any<Session>(), Arg.Any<CancellationToken>());
    }
}
