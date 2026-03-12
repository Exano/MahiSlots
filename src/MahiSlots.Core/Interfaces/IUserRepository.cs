using MahiSlots.Core.Entities;

namespace MahiSlots.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User?> GetByExternalIdentityAsync(string provider, string providerSubject, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    Task AddExternalIdentityAsync(ExternalIdentity identity, CancellationToken ct);
}
