using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Interfaces;

public interface ISpinRepository
{
    Task<Spin?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Spin?> GetByIdempotencyKeyAsync(Guid userId, string idempotencyKey, CancellationToken ct);
    Task AddAsync(Spin spin, CancellationToken ct);
    Task<IReadOnlyList<Spin>> GetHistoryAsync(Guid userId, DateTime? before, int limit, CancellationToken ct);
}
