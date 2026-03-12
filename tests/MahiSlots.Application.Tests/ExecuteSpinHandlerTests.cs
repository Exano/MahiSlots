using FluentAssertions;
using MahiSlots.Application.Spins;
using MahiSlots.Core.Entities;
using MahiSlots.Core.Exceptions;
using MahiSlots.Core.Interfaces;
using NSubstitute;
using CoreWallet = MahiSlots.Core.Entities.Wallet;
using WalletLedgerEntry = MahiSlots.Core.Entities.WalletLedgerEntry;

namespace MahiSlots.Application.Tests;

public sealed class ExecuteSpinHandlerTests
{
    private readonly ISpinRepository _spinRepo = Substitute.For<ISpinRepository>();
    private readonly IWalletRepository _walletRepo = Substitute.For<IWalletRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ExecuteSpinHandler _handler;

    public ExecuteSpinHandlerTests()
    {
        _handler = new ExecuteSpinHandler(_spinRepo, _walletRepo, _unitOfWork);
    }

    private CoreWallet CreateFundedWallet(Guid userId)
    {
        var wallet = CoreWallet.Create(userId);
        wallet.TopOff(); // 1000 credits
        return wallet;
    }

    [Fact]
    public async Task Handle_HappyPath_ExecutesSpin()
    {
        var userId = Guid.NewGuid();
        var wallet = CreateFundedWallet(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-1", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var result = await _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-1"), CancellationToken.None);

        result.WagerAmount.Should().Be(100);
        result.Status.Should().BeOneOf("ResolvedWin", "ResolvedLoss");
        result.Grid.Should().NotBeNull();
        await _spinRepo.Received(1).AddAsync(Arg.Any<Spin>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InsufficientBalance_Throws()
    {
        var userId = Guid.NewGuid();
        var wallet = CoreWallet.Create(userId); // 0 balance
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-2", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var act = () => _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-2"), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .Where(e => e.Code == "INSUFFICIENT_BALANCE");
    }

    [Fact]
    public async Task Handle_IdempotentRequest_ReturnsCachedResult()
    {
        var userId = Guid.NewGuid();
        var existingSpin = Spin.Create(userId, "machine-1", 100, "key-3");
        existingSpin.PostWager();
        existingSpin.Resolve(new Core.GameMath.SpinOutcome(
            new Core.Enums.SymbolType[5][], Array.Empty<Core.GameMath.PaylineResult>(),
            null, 0, 0, "v1.0.0"));

        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-3", Arg.Any<CancellationToken>()).Returns(existingSpin);
        _walletRepo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>()).Returns(CreateFundedWallet(userId));

        var result = await _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-3"), CancellationToken.None);

        result.SpinId.Should().Be(existingSpin.Id);
        await _walletRepo.DidNotReceive().GetByUserIdForUpdateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WalletNotFound_Throws()
    {
        var userId = Guid.NewGuid();
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns((CoreWallet?)null);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-4", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var act = () => _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-4"), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Handle_DebitsWallet()
    {
        var userId = Guid.NewGuid();
        var wallet = CreateFundedWallet(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-5", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        await _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-5"), CancellationToken.None);

        // At minimum, debit entry should have been created
        await _walletRepo.Received().AddLedgerEntryAsync(
            Arg.Is<WalletLedgerEntry>(e => e.Amount == -100),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CreditsWalletOnWin()
    {
        var userId = Guid.NewGuid();
        var wallet = CreateFundedWallet(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((Spin?)null);

        // Run many spins to ensure at least one win
        bool anyWin = false;
        for (int i = 0; i < 50; i++)
        {
            // Refund wallet for each iteration
            var freshWallet = CreateFundedWallet(userId);
            _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(freshWallet);

            var result = await _handler.Handle(
                new ExecuteSpinCommand(userId, "machine-1", 100, $"key-win-{i}"), CancellationToken.None);

            if (result.TotalWinAmount > 0)
            {
                anyWin = true;
                break;
            }
        }

        anyWin.Should().BeTrue("at least one spin in 50 should produce a win");
    }

    [Fact]
    public async Task Handle_SpinRecordsGameConfigVersion()
    {
        var userId = Guid.NewGuid();
        var wallet = CreateFundedWallet(userId);
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-gcv", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var result = await _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 100, "key-gcv"), CancellationToken.None);

        result.GameConfigVersion.Should().Be("v1.0.0");
    }

    [Fact]
    public async Task Handle_FullWagerDebit_LeavesCorrectBalance()
    {
        var userId = Guid.NewGuid();
        var wallet = CreateFundedWallet(userId); // 1000 credits
        _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);
        _spinRepo.GetByIdempotencyKeyAsync(userId, "key-full", Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var result = await _handler.Handle(
            new ExecuteSpinCommand(userId, "machine-1", 1000, "key-full"), CancellationToken.None);

        // After 1000 debit, balance should be 0 + any win
        result.WalletBalance.Should().Be(result.TotalWinAmount);
    }

    [Fact]
    public async Task Handle_MultipleSpins_EachGetsUniqueId()
    {
        var userId = Guid.NewGuid();
        _spinRepo.GetByIdempotencyKeyAsync(userId, Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((Spin?)null);

        var ids = new HashSet<Guid>();
        for (int i = 0; i < 5; i++)
        {
            var wallet = CreateFundedWallet(userId);
            _walletRepo.GetByUserIdForUpdateAsync(userId, Arg.Any<CancellationToken>()).Returns(wallet);

            var result = await _handler.Handle(
                new ExecuteSpinCommand(userId, "machine-1", 100, $"key-multi-{i}"), CancellationToken.None);

            ids.Add(result.SpinId);
        }

        ids.Count.Should().Be(5, "each spin should have a unique ID");
    }
}
