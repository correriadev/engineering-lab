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

public interface IDestinationStep { IAmountStep To(Recipient recipient); }
public interface IAmountStep { Transfer Pay(Money amount); }
public static class Steps
{
    public static IDestinationStep From(Payer payer) => new NeedRecipient(payer);
    private sealed record NeedRecipient(Payer Payer) : IDestinationStep
    {
        public IAmountStep To(Recipient recipient) => new NeedAmount(Payer, recipient);
    }
    private sealed record NeedAmount(Payer Payer, Recipient Recipient) : IAmountStep
    {
        public Transfer Pay(Money amount) => amount.Cents > 0
            ? new(Payer, Recipient, amount) : throw new ArgumentOutOfRangeException(nameof(amount));
    }
}
