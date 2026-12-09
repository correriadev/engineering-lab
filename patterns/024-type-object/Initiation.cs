using System.Collections.ObjectModel;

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

public sealed record AccountRef
{
    public string Value { get; }
    public AccountRef(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value.Trim().ToUpperInvariant();
    }
}

public sealed record Payer(AccountRef Account);
public sealed record Recipient(AccountRef Account);
public sealed record Transfer(Payer From, Recipient To, Money Amount);

public sealed record ChannelType(string Name, long Limit)
{
    public bool Accepts(Money amount) => amount.Cents > 0 && amount.Cents <= Limit;
}
public sealed class ChannelCatalog(IEnumerable<ChannelType> channels)
{
    private readonly IReadOnlyDictionary<string, ChannelType> types =
        new ReadOnlyDictionary<string, ChannelType>(channels.ToDictionary(c => c.Name));
    public ChannelType this[string name] => types[name];
}
