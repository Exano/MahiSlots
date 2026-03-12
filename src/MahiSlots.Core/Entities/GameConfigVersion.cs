namespace MahiSlots.Core.Entities;

public sealed class GameConfigVersion
{
    public Guid Id { get; private set; }
    public string Version { get; private set; } = null!;
    public string ConfigPayload { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private GameConfigVersion() { } // EF Core

    public static GameConfigVersion Create(string version, string configPayload)
    {
        return new GameConfigVersion
        {
            Id = Guid.NewGuid(),
            Version = version,
            ConfigPayload = configPayload,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Deactivate() => IsActive = false;
}
