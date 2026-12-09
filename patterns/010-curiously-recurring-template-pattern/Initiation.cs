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

public abstract class FixtureBuilder<TSelf> where TSelf : FixtureBuilder<TSelf>
{
    public Money Amount { get; private set; }
    protected abstract TSelf Self { get; }
    public TSelf WithAmount(Money amount) { Amount = amount; return Self; }
}
public sealed class KeyFixture : FixtureBuilder<KeyFixture>
{
    protected override KeyFixture Self => this;
    public string? Key { get; private set; }
    public KeyFixture ToKey(string key) { Key = key; return this; }
}
