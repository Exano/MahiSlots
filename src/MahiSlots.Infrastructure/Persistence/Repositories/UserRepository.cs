using MahiSlots.Core.Entities;
using MahiSlots.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MahiSlots.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByExternalIdentityAsync(string provider, string providerSubject, CancellationToken ct)
    {
        var identity = await _db.ExternalIdentities
            .FirstOrDefaultAsync(e => e.Provider == provider && e.ProviderSubject == providerSubject, ct);

        if (identity is null) return null;

        return await _db.Users.FirstOrDefaultAsync(u => u.Id == identity.UserId, ct);
    }

    public async Task AddAsync(User user, CancellationToken ct)
        => await _db.Users.AddAsync(user, ct);

    public async Task AddExternalIdentityAsync(ExternalIdentity identity, CancellationToken ct)
        => await _db.ExternalIdentities.AddAsync(identity, ct);
}
