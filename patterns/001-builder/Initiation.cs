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
public sealed record Receipt(Transfer Payment, IReadOnlyList<string> Notes);

public sealed class ReceiptBuilder(Transfer payment)
{
    private readonly List<string> notes = [];
    public ReceiptBuilder Add(string text) { notes.Add(text); return this; }
    public Receipt Build() => new(payment, Array.AsReadOnly(notes.ToArray()));
}

public sealed class SharedNotesBuilder(Transfer payment)
{
    private readonly List<string> notes = [];
    public void Add(string text) => notes.Add(text);
    public Receipt Build() => new(payment, notes);
}
