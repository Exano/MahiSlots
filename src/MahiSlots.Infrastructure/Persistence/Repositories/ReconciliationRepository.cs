using MahiSlots.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence.Repositories;

public sealed class ReconciliationRepository : IReconciliationRepository
{
    private readonly AppDbContext _db;

    public ReconciliationRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<(Guid WalletId, Guid UserId, long SnapshotBalance)>> GetAllWalletSnapshotsAsync(CancellationToken ct)
    {
        return await _db.Wallets
            .Select(w => new { w.Id, w.UserId, w.CurrentBalance })
            .AsNoTracking()
            .ToListAsync(ct)
            .ContinueWith(t => (IReadOnlyList<(Guid, Guid, long)>)t.Result
                .Select(w => (w.Id, w.UserId, w.CurrentBalance))
                .ToList(), ct);
    }

    public async Task<long> GetLedgerSumAsync(Guid walletId, CancellationToken ct)
    {
        return await _db.WalletLedgerEntries
            .Where(e => e.WalletId == walletId)
            .SumAsync(e => e.Amount, ct);
    }
}
