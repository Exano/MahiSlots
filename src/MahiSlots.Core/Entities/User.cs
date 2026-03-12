using MahiSlots.Core.Enums;

namespace MahiSlots.Core.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string DisplayName { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { } // EF Core

    public static User Create(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name cannot be empty.", nameof(displayName));

        return new User
        {
            Id = Guid.NewGuid(),
            DisplayName = displayName,
            Role = UserRole.Player,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void PromoteToAdmin() => Role = UserRole.Admin;
}
