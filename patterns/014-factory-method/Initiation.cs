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

public interface IReceiptFormat { string Format(Transfer payment); }
public sealed class CompactFormat : IReceiptFormat
{
    public string Format(Transfer p) => $"{p.To.Account.Value};{p.Amount.Cents}";
}

public abstract class ReceiptIssuer
{
    protected abstract IReceiptFormat CreateFormat();
    public string Issue(Transfer payment) => CreateFormat().Format(payment);
}
public sealed class CompactIssuer : ReceiptIssuer
{
    protected override IReceiptFormat CreateFormat() => new CompactFormat();
}
