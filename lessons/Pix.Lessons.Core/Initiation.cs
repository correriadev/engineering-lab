using System.Collections.ObjectModel;

namespace Pix.Lessons.Core.Initiation;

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

public sealed record Draft(string Destination, List<string> Notes)
{
    public Draft CopyTo(string destination) => new(destination, [.. Notes]);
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

public sealed record PropertyKey<T>(string Name);
public sealed class ReceiptProperties
{
    private readonly Dictionary<string, object> values = [];
    public void Set<T>(PropertyKey<T> key, T value) where T : notnull => values[key.Name] = value;
    public T Get<T>(PropertyKey<T> key) => values[key.Name] is T value
        ? value : throw new FormatException(key.Name);
}

public interface IRouteFactory
{
    Func<string, bool> Validator { get; }
    Func<string, string> Encoder { get; }
}

public sealed class KeyRoute : IRouteFactory
{
    public Func<string, bool> Validator => value => value.Contains('@');
    public Func<string, string> Encoder => value => $"key:{value}";
}

public sealed class AccountRoute : IRouteFactory
{
    public Func<string, bool> Validator => value => value.Length > 0 && value.All(char.IsAsciiDigit);
    public Func<string, string> Encoder => value => $"account:{value}";
}

public static class Routes
{
    public static IRouteFactory Create(string mode) => mode switch
    {
        "key" => new KeyRoute(),
        "account" => new AccountRoute(),
        _ => throw new ArgumentException("Unknown route", nameof(mode))
    };

    public static string Submit(IRouteFactory family, string destination) =>
        family.Validator(destination) ? family.Encoder(destination) : throw new FormatException(destination);
}

public sealed class RouteKit
{
    private readonly Dictionary<string, Func<IRouteFactory>> registrations;
    public RouteKit(Dictionary<string, Func<IRouteFactory>> registrations, IEnumerable<string> required)
    {
        this.registrations = new(registrations);
        foreach (var mode in required)
            if (!this.registrations.ContainsKey(mode)) throw new ArgumentException($"Missing route {mode}");
    }
    public IRouteFactory Create(string mode) => registrations[mode]();
}

public interface IReceiptFormat { string Format(Transfer payment); }
public sealed class CompactFormat : IReceiptFormat
{
    public string Format(Transfer p) => $"{p.To.Account.Value};{p.Amount.Cents}";
}
public sealed class ReceiptDelivery(IReceiptFormat format, Action<string> channel)
{
    public void Deliver(Transfer payment) => channel(format.Format(payment));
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

public sealed class PaymentSimulator(Func<DateTimeOffset> clock, Action<Money> send, Action<DateTimeOffset> record)
{
    public void Submit(Money amount) { send(amount); record(clock()); }
    public DateTimeOffset Now => clock();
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

public interface IReceiptLookup { string Get(string id); }
public sealed class Extensions
{
    private readonly Dictionary<Type, object> byType = [];
    public void Register<T>(T value) where T : class => byType[typeof(T)] = value;
    public T? Find<T>() where T : class => byType.GetValueOrDefault(typeof(T)) as T;
}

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

public sealed class Reservation(long opening)
{
    private long reserved;
    public long Reserved => reserved;
    public long Available => opening - reserved;
    public void Hold(long cents)
    {
        if (cents <= 0 || cents > Available) throw new ArgumentOutOfRangeException(nameof(cents));
        reserved += cents;
    }
}

public sealed record PayerRole(Participant Participant);
public sealed record ReceiverRole(Participant Participant);
public sealed record Participant(string Id)
{
    public PayerRole AsPayer() => new(this);
    public ReceiverRole AsReceiver() => new(this);
}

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
