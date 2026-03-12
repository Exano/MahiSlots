using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence.Repositories;

public sealed class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _db;

    public WalletRepository(AppDbContext db) => _db = db;

    public async Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct)
        => await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId, ct);

    public async Task<Wallet?> GetByUserIdForUpdateAsync(Guid userId, CancellationToken ct)
    {
        // Pessimistic lock: SELECT ... FOR UPDATE prevents concurrent modifications
        return await _db.Wallets
            .FromSqlInterpolated($"SELECT * FROM wallets WHERE user_id = {userId} FOR UPDATE")
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddAsync(Wallet wallet, CancellationToken ct)
        => await _db.Wallets.AddAsync(wallet, ct);

    public async Task AddLedgerEntryAsync(WalletLedgerEntry entry, CancellationToken ct)
        => await _db.WalletLedgerEntries.AddAsync(entry, ct);

    public async Task<IReadOnlyList<WalletLedgerEntry>> GetLedgerEntriesAsync(
        Guid walletId, DateTime? before, int limit, CancellationToken ct)
    {
        var query = _db.WalletLedgerEntries
            .Where(e => e.WalletId == walletId);

        if (before.HasValue)
            query = query.Where(e => e.CreatedAt < before.Value);

        return await query
            .OrderByDescending(e => e.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<bool> HasLedgerEntryWithIdempotencyKeyAsync(
        Guid walletId, string idempotencyKey, CancellationToken ct)
    {
        return await _db.WalletLedgerEntries
            .AnyAsync(e => e.WalletId == walletId && e.IdempotencyKey == idempotencyKey, ct);
    }
}
