using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Interfaces;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Session session, CancellationToken ct);
}
