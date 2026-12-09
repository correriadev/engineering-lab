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

public sealed class FluentPayment
{
    private Payer? payer;
    private Recipient? recipient;
    private Money? amount;
    public FluentPayment From(Payer from) { payer = from; return this; }
    public FluentPayment To(Recipient to) { recipient = to; return this; }
    public FluentPayment Pay(Money value) { amount = value; return this; }
    public Transfer Build() => payer is not null && recipient is not null && amount is { Cents: > 0 } price
        ? new(payer, recipient, price) : throw new InvalidOperationException("Incomplete transfer");
}
