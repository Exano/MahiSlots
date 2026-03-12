using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _db;

    public SessionRepository(AppDbContext db) => _db = db;

    public async Task<Session?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Sessions.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AddAsync(Session session, CancellationToken ct)
        => await _db.Sessions.AddAsync(session, ct);
}
