using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence.Repositories;

public sealed class SpinRepository : ISpinRepository
{
    private readonly AppDbContext _db;

    public SpinRepository(AppDbContext db) => _db = db;

    public async Task<Spin?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Spins.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<Spin?> GetByIdempotencyKeyAsync(Guid userId, string idempotencyKey, CancellationToken ct)
        => await _db.Spins.FirstOrDefaultAsync(
            s => s.UserId == userId && s.IdempotencyKey == idempotencyKey, ct);

    public async Task AddAsync(Spin spin, CancellationToken ct)
        => await _db.Spins.AddAsync(spin, ct);

    public async Task<IReadOnlyList<Spin>> GetHistoryAsync(
        Guid userId, DateTime? before, int limit, CancellationToken ct)
    {
        var query = _db.Spins.Where(s => s.UserId == userId);

        if (before.HasValue)
            query = query.Where(s => s.CreatedAt < before.Value);

        return await query
            .OrderByDescending(s => s.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }
}
