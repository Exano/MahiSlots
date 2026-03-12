namespace MahiSlots.Core.Interfaces;

public interface IReconciliationRepository
{
    Task<IReadOnlyList<(Guid WalletId, Guid UserId, long SnapshotBalance)>> GetAllWalletSnapshotsAsync(CancellationToken ct);
    Task<long> GetLedgerSumAsync(Guid walletId, CancellationToken ct);
}
