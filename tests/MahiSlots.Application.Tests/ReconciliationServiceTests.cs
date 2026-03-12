using FluentAssertions;
using MahiSlots.Application.Reconciliation;
using MahiSlots.Core.Interfaces;
using NSubstitute;

namespace MahiSlots.Application.Tests;

public sealed class ReconciliationServiceTests
{
    private readonly IReconciliationRepository _repo = Substitute.For<IReconciliationRepository>();
    private readonly ReconciliationService _service;

    public ReconciliationServiceTests()
    {
        _service = new ReconciliationService(_repo);
    }

    [Fact]
    public async Task Reconcile_AllMatch_ReturnsNoMismatches()
    {
        var walletId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _repo.GetAllWalletSnapshotsAsync(Arg.Any<CancellationToken>())
            .Returns(new List<(Guid, Guid, long)> { (walletId, userId, 1000) });
        _repo.GetLedgerSumAsync(walletId, Arg.Any<CancellationToken>())
            .Returns(1000);

        var result = await _service.ReconcileAsync(CancellationToken.None);

        result.TotalWallets.Should().Be(1);
        result.MismatchCount.Should().Be(0);
        result.Mismatches.Should().BeEmpty();
    }

    [Fact]
    public async Task Reconcile_Mismatch_ReportsDiscrepancy()
    {
        var walletId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _repo.GetAllWalletSnapshotsAsync(Arg.Any<CancellationToken>())
            .Returns(new List<(Guid, Guid, long)> { (walletId, userId, 1000) });
        _repo.GetLedgerSumAsync(walletId, Arg.Any<CancellationToken>())
            .Returns(900); // 100 discrepancy

        var result = await _service.ReconcileAsync(CancellationToken.None);

        result.MismatchCount.Should().Be(1);
        result.Mismatches.Should().ContainSingle(m =>
            m.WalletId == walletId &&
            m.SnapshotBalance == 1000 &&
            m.LedgerSum == 900 &&
            m.Discrepancy == 100);
    }

    [Fact]
    public async Task Reconcile_MultipleWallets_OnlyReportsMismatches()
    {
        var w1 = Guid.NewGuid();
        var w2 = Guid.NewGuid();
        var w3 = Guid.NewGuid();
        var u1 = Guid.NewGuid();
        var u2 = Guid.NewGuid();
        var u3 = Guid.NewGuid();

        _repo.GetAllWalletSnapshotsAsync(Arg.Any<CancellationToken>())
            .Returns(new List<(Guid, Guid, long)>
            {
                (w1, u1, 500),
                (w2, u2, 1000),
                (w3, u3, 0),
            });

        _repo.GetLedgerSumAsync(w1, Arg.Any<CancellationToken>()).Returns(500);  // Match
        _repo.GetLedgerSumAsync(w2, Arg.Any<CancellationToken>()).Returns(800);  // Mismatch
        _repo.GetLedgerSumAsync(w3, Arg.Any<CancellationToken>()).Returns(0);    // Match

        var result = await _service.ReconcileAsync(CancellationToken.None);

        result.TotalWallets.Should().Be(3);
        result.MismatchCount.Should().Be(1);
        result.Mismatches.Should().ContainSingle(m => m.WalletId == w2);
    }

    [Fact]
    public async Task Reconcile_EmptyDatabase_ReturnsZero()
    {
        _repo.GetAllWalletSnapshotsAsync(Arg.Any<CancellationToken>())
            .Returns(new List<(Guid, Guid, long)>());

        var result = await _service.ReconcileAsync(CancellationToken.None);

        result.TotalWallets.Should().Be(0);
        result.MismatchCount.Should().Be(0);
    }
}
