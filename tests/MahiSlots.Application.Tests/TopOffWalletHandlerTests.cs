using FluentAssertions;
using MahiSlots.Application.Wallet;
using MahiSlots.Core.Exceptions;
using MahiSlots.Core.Interfaces;
using NSubstitute;
using CoreWallet = MahiSlots.Core.Entities.Wallet;
using WalletLedgerEntry = MahiSlots.Core.Entities.WalletLedgerEntry;

namespace MahiSlots.Application.Tests;

public sealed class TopOffWalletHandlerTests
{
    private readonly IWalletRepository _walletRepo = Substitute.For<IWalletRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TopOffWalletHandler _handler;

    public TopOffWalletHandlerTests()
    {
        _handler = new TopOffWalletHandler(_walletRepo, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WhenWalletBelowThreshold_TopsOff()
    {
        var userId = Guid.NewGuid();
        var wallet = CoreWallet.Create(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);

        var result = await _handler.Handle(
            new TopOffWalletCommand(userId, "key-1"), CancellationToken.None);

        result.NewBalance.Should().Be(CoreWallet.TopOffAmount);
        result.AmountAdded.Should().Be(CoreWallet.TopOffAmount);
        await _walletRepo.Received(1).AddLedgerEntryAsync(Arg.Any<WalletLedgerEntry>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenWalletAboveThreshold_ThrowsDomainException()
    {
        var userId = Guid.NewGuid();
        var wallet = CoreWallet.Create(userId);
        wallet.TopOff(); // Balance now 1000
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);

        var act = () => _handler.Handle(
            new TopOffWalletCommand(userId, "key-2"), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.Code == "TOP_OFF_NOT_ALLOWED");
    }

    [Fact]
    public async Task Handle_WhenWalletNotFound_Throws()
    {
        var userId = Guid.NewGuid();
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns((CoreWallet?)null);

        var act = () => _handler.Handle(
            new TopOffWalletCommand(userId, "key-3"), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_WhenWithinCooldown_ThrowsDomainException()
    {
        var userId = Guid.NewGuid();
        var wallet = CoreWallet.Create(userId);
        wallet.TopOff();
        wallet.Debit(900, Core.Enums.LedgerEventType.SpinBet);

        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);

        var act = () => _handler.Handle(
            new TopOffWalletCommand(userId, "key-4"), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.Code == "TOP_OFF_NOT_ALLOWED");
    }

    [Fact]
    public async Task Handle_CreatesLedgerEntry()
    {
        var userId = Guid.NewGuid();
        var wallet = CoreWallet.Create(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);

        await _handler.Handle(new TopOffWalletCommand(userId, "key-5"), CancellationToken.None);

        await _walletRepo.Received(1).AddLedgerEntryAsync(
            Arg.Is<WalletLedgerEntry>(e =>
                e.Amount == CoreWallet.TopOffAmount &&
                e.EventType == Core.Enums.LedgerEventType.TopOff),
            Arg.Any<CancellationToken>());
    }
}
