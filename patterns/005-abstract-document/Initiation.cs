namespace InstantPayments.Lessons.Core.Initiation;

public readonly record struct Money(long Cents)
{
    public decimal Reais => Cents / 100m;

    public static Money FromReais(decimal reais)
    {
        var cents = checked(reais * 100m);
        if (decimal.Truncate(cents) != cents)
            throw new ArgumentOutOfRangeException(nameof(reais), "BRL accepts two decimal places.");
        return new Money(checked((long)cents));
    }

    public static Money operator +(Money a, Money b) => new(checked(a.Cents + b.Cents));
}

public abstract class PropertyDocument(IReadOnlyDictionary<string, object> extensions)
{
    public T? Optional<T>(string key) where T : class =>
        extensions.TryGetValue(key, out var value)
            ? value as T ?? throw new FormatException($"Invalid type for {key}.")
            : null;
}

public sealed class ReceiptDocument(Money amount, IReadOnlyDictionary<string, object> extensions)
    : PropertyDocument(extensions)
{
    public Money Amount { get; } = amount;
}
