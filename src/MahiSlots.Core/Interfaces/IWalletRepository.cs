using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct);

    /// <summary>
    /// Loads wallet with a pessimistic row lock (SELECT ... FOR UPDATE) to prevent
    /// concurrent modifications during balance-affecting operations.
    /// </summary>
    Task<Wallet?> GetByUserIdForUpdateAsync(Guid userId, CancellationToken ct);

    Task AddAsync(Wallet wallet, CancellationToken ct);
    Task AddLedgerEntryAsync(WalletLedgerEntry entry, CancellationToken ct);
    Task<IReadOnlyList<WalletLedgerEntry>> GetLedgerEntriesAsync(
        Guid walletId, DateTime? before, int limit, CancellationToken ct);
    Task<bool> HasLedgerEntryWithIdempotencyKeyAsync(
        Guid walletId, string idempotencyKey, CancellationToken ct);
}
