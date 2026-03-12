using MahiSlots.Core.Interfaces;

namespace MahiSlots.Application.Reconciliation;

public sealed record ReconciliationResult(
    int TotalWallets,
    int MismatchCount,
    IReadOnlyList<WalletMismatch> Mismatches);

public sealed record WalletMismatch(
    Guid WalletId,
    Guid UserId,
    long SnapshotBalance,
    long LedgerSum,
    long Discrepancy);

public sealed class ReconciliationService
{
    private readonly IReconciliationRepository _repo;

    public ReconciliationService(IReconciliationRepository repo) => _repo = repo;

    public async Task<ReconciliationResult> ReconcileAsync(CancellationToken ct)
    {
        var walletSnapshots = await _repo.GetAllWalletSnapshotsAsync(ct);
        var mismatches = new List<WalletMismatch>();

        foreach (var (walletId, userId, snapshotBalance) in walletSnapshots)
        {
            var ledgerSum = await _repo.GetLedgerSumAsync(walletId, ct);

            if (snapshotBalance != ledgerSum)
            {
                mismatches.Add(new WalletMismatch(
                    walletId, userId, snapshotBalance, ledgerSum, snapshotBalance - ledgerSum));
            }
        }

        return new ReconciliationResult(walletSnapshots.Count, mismatches.Count, mismatches);
    }
}
