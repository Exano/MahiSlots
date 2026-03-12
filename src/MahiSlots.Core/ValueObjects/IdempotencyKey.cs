namespace MahiSlots.Core.ValueObjects;

public sealed record IdempotencyKey
{
    public string Value { get; }

    public IdempotencyKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Idempotency key cannot be empty.", nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
