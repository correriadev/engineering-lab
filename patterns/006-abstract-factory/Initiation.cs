namespace InstantPayments.Lessons.Core.Initiation;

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
